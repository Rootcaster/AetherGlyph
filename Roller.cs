using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Dalamud.Game.Chat;
using Dalamud.Game.Text;
using FFXIVClientStructs.FFXIV.Client.System.String;
using FFXIVClientStructs.FFXIV.Client.UI;

namespace AetherGlyph;

public enum RollKind
{
    Action,
    Recovery,
}

public sealed class PendingRoll
{
    public RollKind Kind;
    public Character Char = null!;
    public RollPlan? Plan;
    public string Announce = "";
    public DateTime SentAt;
    public int Max = 20;
}

public sealed record HistoryEntry(DateTime Time, string Who, string Text, bool? Success);

/// <param name="DiceCommand">Commande du dé du jeu, ou null si le plugin doit tirer lui-même.</param>
/// <param name="DiceInChannel">Vrai : le dé s'affiche comme un message du canal (/dice). Faux : message système (/random).</param>
public sealed record ChatChannel(string Label, string Prefix, string? DiceCommand, XivChatType Type, bool DiceInChannel = true)
{
    /// <summary>Canal vu par des joueurs hors de la table : demande une confirmation avant chaque envoi.</summary>
    public bool IsPublic => this.Type == XivChatType.Say;
}

/// <summary>Envoie les annonces et les dés dans le chat, lit le résultat et l'applique à la fiche.</summary>
public sealed partial class Roller
{
    public static readonly ChatChannel[] Channels =
    [
        new("Groupe", "/p", "/dice party", XivChatType.Party),
        new("Dire (dé : /random)", "/s", "/random", XivChatType.Say, false),
        new("Alliance", "/a", "/dice alliance", XivChatType.Alliance),
        new("Compagnie libre", "/fc", "/dice fc", XivChatType.FreeCompany),
        new("Écho (test, visible de toi seul)", "/echo", null, XivChatType.Echo),
    ];

    private const int MaxChatBytes = 420;
    private static readonly TimeSpan DetectWindow = TimeSpan.FromSeconds(20);

    private readonly Configuration config;
    private readonly Queue<string> outbox = new();
    private DateTime lastSend = DateTime.MinValue;
    private DateTime lastSaySend = DateTime.MinValue;

    public readonly List<HistoryEntry> History = [];
    public PendingRoll? Pending;
    public HistoryEntry? Last;

    /// <summary>Points de récupération restant à répartir dans les Réserves.</summary>
    public int RecoveryPoints;

    public int? DetectedDifficulty;
    public string DetectedFrom = "";
    public int? DetectedPool;
    public int? DetectedMode;
    public int? DetectedDamage;

    public int QueuedMessages => this.outbox.Count;

    public void ClearQueue() => this.outbox.Clear();

    public Roller(Configuration config) => this.config = config;

    public ChatChannel Channel => Channels[Math.Clamp(this.config.Channel, 0, Channels.Length - 1)];

    private bool GameDice => this.config.UseGameDice && this.Channel.DiceCommand != null;

    // ---------------------------------------------------------------- jets

    public void RollAction(Character c, RollPlan plan)
    {
        if (this.Pending != null) return;
        plan.Compute(c);
        c.Cur[plan.Pool] = Math.Max(0, c.Cur[plan.Pool] - plan.Cost);
        var announce = plan.Announce();

        if (plan.FinalDifficulty <= 0)
        {
            this.Say(announce + this.StateSuffix(c));
            this.Log(c, announce, true);
            this.config.Save();
            return;
        }

        var pending = new PendingRoll { Kind = RollKind.Action, Char = c, Plan = plan, Announce = announce, SentAt = DateTime.UtcNow, Max = 20 };
        this.Start(pending);
    }

    public void RollRecovery(Character c, int slot)
    {
        if (this.Pending != null) return;
        c.Recoveries[slot] = true;
        var announce = $"(Récupération · {Rules.RecoveryNames[slot].ToLowerInvariant()} · 1d6 + Rang {c.Rank})";
        this.Start(new PendingRoll { Kind = RollKind.Recovery, Char = c, Announce = announce, SentAt = DateTime.UtcNow, Max = 6 });
    }

    private void Start(PendingRoll pending)
    {
        this.Pending = pending;
        if (this.GameDice)
        {
            this.Say(pending.Announce);
            this.outbox.Enqueue($"{this.Channel.DiceCommand} {pending.Max}");
        }
        else
        {
            this.Resolve(Random.Shared.Next(1, pending.Max + 1));
        }

        this.config.Save();
    }

    /// <summary>Applique un résultat de dé au jet en attente (détecté dans le chat ou saisi à la main).</summary>
    public void Resolve(int roll)
    {
        var p = this.Pending;
        if (p == null) return;
        this.Pending = null;
        roll = Math.Clamp(roll, 1, p.Max);

        string verdict;
        bool? success = null;
        if (p.Kind == RollKind.Recovery)
        {
            var total = roll + p.Char.Rank;
            this.RecoveryPoints += total;
            verdict = $"récupère {roll} + {p.Char.Rank} = {total} points à répartir";
        }
        else
        {
            var plan = p.Plan!;
            var ok = roll >= plan.Threshold;
            success = ok;
            if (plan.Mode == 1)
            {
                verdict = ok ? $"Touché · {plan.AttackDamage(roll)} dégâts avant Armure" : "Raté";
            }
            else if (plan.Mode == 2)
            {
                if (ok)
                {
                    verdict = "Défense réussie";
                }
                else
                {
                    var taken = Math.Max(0, plan.IncomingDamage - p.Char.Armor);
                    p.Char.TakeDamage(taken);
                    verdict = $"Touché · encaisse {plan.IncomingDamage} − {p.Char.Armor} d'Armure = {taken}";
                }
            }
            else
            {
                verdict = ok ? "Réussite" : "Échec";
            }

            if (roll == 1)
            {
                verdict += " · 1 : intrusion du MJ";
            }
            else if (ok)
            {
                var special = Rules.SpecialText(roll, plan.Weakened);
                if (special.Length > 0) verdict += " · " + special + (plan.Mode == 1 ? ", déjà compté" : "");
            }

            if (roll == 20 && plan.Cost > 0)
                p.Char.Cur[plan.Pool] = Math.Min(p.Char.Max[plan.Pool], p.Char.Cur[plan.Pool] + plan.Cost);
        }

        if (this.GameDice)
        {
            if (this.config.PostVerdict)
                this.Say(p.Kind == RollKind.Action ? $"→ {roll} contre seuil {p.Plan!.Threshold} : {verdict}{this.StateSuffix(p.Char)}" : $"→ {verdict}");
        }
        else
        {
            this.Say($"{p.Announce} d{p.Max} = {roll} : {verdict}{(p.Kind == RollKind.Action ? this.StateSuffix(p.Char) : "")}");
        }

        this.Log(p.Char, $"{p.Announce} → {roll} : {verdict}", success);
        this.config.Save();
    }

    /// <summary>Annule le jet en attente et rend les points dépensés.</summary>
    public void Cancel()
    {
        var p = this.Pending;
        if (p == null) return;
        this.Pending = null;
        if (p.Kind == RollKind.Action && p.Plan!.Cost > 0)
            p.Char.Cur[p.Plan.Pool] = Math.Min(p.Char.Max[p.Plan.Pool], p.Char.Cur[p.Plan.Pool] + p.Plan.Cost);
        if (p.Kind == RollKind.Recovery)
            for (var i = 3; i >= 0; i--)
                if (p.Char.Recoveries[i]) { p.Char.Recoveries[i] = false; break; }
        this.config.Save();
    }

    private string StateSuffix(Character c) => this.config.ShareState ? " " + ShareCode.StateTag(c) : "";

    /// <summary>Annonce les Réserves du personnage dans le canal, pour le plugin du MJ.</summary>
    public void SayState(Character c) => this.Say(ShareCode.StateTag(c, true));

    private void Log(Character c, string text, bool? success)
    {
        this.Last = new HistoryEntry(DateTime.Now, c.Name, text, success);
        this.History.Insert(0, this.Last);
        if (this.History.Count > 30) this.History.RemoveAt(this.History.Count - 1);
    }

    // ---------------------------------------------------------------- chat sortant

    /// <summary>Envoie un texte dans le canal choisi.</summary>
    public void Say(string text) => this.outbox.Enqueue($"{this.Channel.Prefix} {text}");

    /// <summary>Envoie un texte long : un message par ligne, les lignes trop longues coupées entre deux mots.</summary>
    public void SayLong(string text)
    {
        foreach (var chunk in SplitForChat(text)) this.Say(chunk);
    }

    /// <summary>Découpe un texte en messages qui tiennent dans la limite du chat (500 octets, préfixe compris).</summary>
    public static List<string> SplitForChat(string text)
    {
        var result = new List<string>();
        foreach (var rawLine in text.Replace("\r", "").Split('\n'))
        {
            var current = "";
            foreach (var word in rawLine.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var piece = word;
                // Un « mot » plus long que la limite est coupé de force.
                while (System.Text.Encoding.UTF8.GetByteCount(piece) > MaxChatBytes)
                {
                    if (current.Length > 0)
                    {
                        result.Add(current);
                        current = "";
                    }

                    var cut = Math.Min(piece.Length, MaxChatBytes / 4);
                    result.Add(piece[..cut]);
                    piece = piece[cut..];
                }

                var candidate = current.Length == 0 ? piece : current + " " + piece;
                if (System.Text.Encoding.UTF8.GetByteCount(candidate) > MaxChatBytes)
                {
                    result.Add(current);
                    current = piece;
                }
                else
                {
                    current = candidate;
                }
            }

            if (current.Length > 0) result.Add(current);
        }

        return result;
    }

    private static bool IsSayLine(string line) => line.StartsWith("/s ", StringComparison.Ordinal);

    /// <summary>Secondes avant le prochain envoi de la file (0 = tout de suite ou file vide).</summary>
    public double NextSendIn
    {
        get
        {
            if (this.outbox.Count == 0) return 0;
            var now = DateTime.UtcNow;
            var wait = Math.Clamp(this.config.SendDelay, 0.3f, 10f) - (now - this.lastSend).TotalSeconds;
            // Le /random qui suit une annonce en /dire n'est pas un message « dire » : il n'attend que le délai court.
            if (IsSayLine(this.outbox.Peek()))
                wait = Math.Max(wait, Math.Clamp(this.config.SayDelay, 0.3f, 10f) - (now - this.lastSaySend).TotalSeconds);
            return Math.Max(0, wait);
        }
    }

    /// <summary>À appeler à chaque frame : envoie les messages en file, espacés pour ne pas être rejetés.</summary>
    public void Update()
    {
        if (this.outbox.Count == 0) return;
        if (this.NextSendIn > 0) return;
        var now = DateTime.UtcNow;
        var line = this.outbox.Dequeue();
        this.lastSend = now;
        if (IsSayLine(line)) this.lastSaySend = now;
        try
        {
            SendChat(line);
        }
        catch (Exception e)
        {
            Plugin.Log.Error(e, "Envoi dans le chat impossible : {Line}", line);
        }
    }

    private static unsafe void SendChat(string line)
    {
        line = line.Replace('\r', ' ').Replace('\n', ' ').Trim();
        if (line.Length == 0) return;
        var str = Utf8String.FromString(line);
        try
        {
            str->SanitizeString((AllowedEntities)0x27F, null);
            if (str->Length is 0 or > 500)
            {
                Plugin.Log.Warning("Message vide ou trop long, non envoyé.");
                return;
            }

            UIModule.Instance()->ProcessChatBoxEntry(str);
        }
        finally
        {
            str->Dtor(true);
        }
    }

    // ---------------------------------------------------------------- chat entrant

    [GeneratedRegex(@"\([^)]*\)")]
    private static partial Regex ParensRegex();

    [GeneratedRegex(@"\d+")]
    private static partial Regex IntRegex();

    [GeneratedRegex(@"\b(?:diff(?:icult[ée])?|niv(?:eau)?)\.?\s*(?:de\s+)?[:=]?\s*(\d{1,2})\b", RegexOptions.IgnoreCase)]
    private static partial Regex DifficultyRegex();

    [GeneratedRegex(@"Défense\b.*?(\d{1,2})\s*dégâts", RegexOptions.IgnoreCase)]
    private static partial Regex DefenseRegex();

    /// <summary>Dernier entier entre 1 et max, hors parenthèses : « Lancer de dés ! (1-20) 14 » donne 14.</summary>
    public static int? ParseDice(string text, int max)
    {
        var stripped = ParensRegex().Replace(text, " ");
        int? found = null;
        foreach (Match m in IntRegex().Matches(stripped))
            if (int.TryParse(m.Value, out var v) && v >= 1 && v <= max) found = v;
        return found;
    }

    private static bool IsConversation(XivChatType type) =>
        type is XivChatType.Party or XivChatType.Say or XivChatType.Alliance or XivChatType.FreeCompany
            or XivChatType.Yell or XivChatType.Shout or XivChatType.CustomEmote or XivChatType.CrossParty;

    public void OnChat(IChatMessage message)
    {
        var type = message.LogKind;
        var text = message.Message.TextValue;
        var sender = message.Sender.TextValue;
        var me = Plugin.PlayerState.IsLoaded ? Plugin.PlayerState.CharacterName : "";
        var mine = me.Length > 0 && sender.Contains(me, StringComparison.Ordinal);

        var p = this.Pending;
        if (p != null && this.GameDice && DateTime.UtcNow - p.SentAt < DetectWindow && !text.Contains(p.Announce, StringComparison.Ordinal))
        {
            // /dice : message du canal signé par moi. /random : message système « Vous obtenez un 14 (sur 20) ».
            var channel = this.Channel;
            var candidate = channel.DiceInChannel
                ? mine && type == channel.Type
                : !IsConversation(type) && (sender.Length == 0 || mine) && text.Contains(p.Max.ToString(), StringComparison.Ordinal)
                  && (mine || text.Contains("Vous", StringComparison.OrdinalIgnoreCase) || text.Contains("You", StringComparison.OrdinalIgnoreCase)
                      || (me.Length > 0 && text.Contains(me, StringComparison.Ordinal)));
            if (candidate)
            {
                var roll = ParseDice(text, p.Max);
                Plugin.Log.Debug("Dé attendu, message reçu ({Type}) : « {Text} » → {Roll}", type, text, roll?.ToString() ?? "non lu");
                if (roll != null)
                {
                    this.Resolve(roll.Value);
                    return;
                }
            }
        }

        // Côté MJ : un résultat de joueur porte ses Réserves, on met sa fiche à jour.
        if (IsConversation(type) && ShareCode.ApplyChat(this.config.Gm.Party, sender, text)) return;

        if (mine || !this.config.DetectGmDifficulty) return;
        if (!IsConversation(type)) return;
        var gm = this.config.GmName.Trim();
        if (gm.Length > 0 && !sender.Contains(gm, StringComparison.OrdinalIgnoreCase)) return;
        // Annonce d'un autre joueur, « (Puissance · Diff 4 → 2 · seuil 6) » : ce n'est pas le MJ.
        if (text.Contains('→') || text.Contains("· seuil", StringComparison.OrdinalIgnoreCase)
            || text.Contains("· réussite", StringComparison.OrdinalIgnoreCase)) return;
        // Rappel de règles envoyé par le MJ : il cite des Difficultés en exemple, ce n'est pas une annonce.
        if (text.Contains("[Règles]", StringComparison.OrdinalIgnoreCase)) return;
        var match = DifficultyRegex().Match(text);
        if (!match.Success || !int.TryParse(match.Groups[1].Value, out var diff) || diff > 10) return;
        this.DetectedDifficulty = diff;
        this.DetectedFrom = sender;
        this.DetectedPool = null;
        this.DetectedMode = null;
        this.DetectedDamage = null;

        // Annonces du plugin côté MJ : « Jet de Célérité : … », « … ! Défense : Niveau 4, seuil 12, 4 dégâts », « … pour l'attaquer, … ».
        var defense = DefenseRegex().Match(text);
        if (defense.Success)
        {
            this.DetectedMode = 2;
            if (int.TryParse(defense.Groups[1].Value, out var dmg)) this.DetectedDamage = dmg;
        }
        else if (text.Contains("pour l'attaquer", StringComparison.OrdinalIgnoreCase))
        {
            this.DetectedMode = 1;
        }
        else if (text.Contains("Jet de ", StringComparison.OrdinalIgnoreCase) || text.Contains("Jet d'", StringComparison.OrdinalIgnoreCase)
                 || text.Contains("Jet au choix", StringComparison.OrdinalIgnoreCase))
        {
            this.DetectedMode = 0;
            for (var i = 0; i < 3; i++)
                if (text.Contains(Rules.RollNames[i], StringComparison.OrdinalIgnoreCase)
                    || text.Contains("Jet de " + Rules.PoolNames[i], StringComparison.OrdinalIgnoreCase)) this.DetectedPool = i;
        }
    }
}
