using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace AetherGlyph;

public sealed partial class MainWindow : Window
{
    private static readonly Vector4 Green = new(0.45f, 0.85f, 0.55f, 1f);
    private static readonly Vector4 Red = new(0.95f, 0.45f, 0.45f, 1f);
    private static readonly Vector4 Gold = new(0.83f, 0.70f, 0.42f, 1f);
    private static readonly Vector4 Crystal = new(0.44f, 0.76f, 0.87f, 1f);
    private static readonly Vector4 Soft = new(0.62f, 0.67f, 0.73f, 1f);
    private static readonly Vector4[] PoolColors =
    [
        new(0.75f, 0.33f, 0.30f, 1f),
        new(0.35f, 0.62f, 0.36f, 1f),
        new(0.28f, 0.52f, 0.78f, 1f),
    ];

    private readonly Plugin plugin;
    private readonly RollPlan plan = new() { GmDifficulty = 3 };
    private int skillIndex;
    private int manualRoll = 10;
    private int damage;
    private bool ignoreArmor;
    private DateTime lastSave = DateTime.UtcNow;
    private readonly System.Collections.Generic.HashSet<Modifier> checkedMods = [];
    private int manualAssets;
    private int manualEases;
    private int manualBonus;
    private int manualCost;
    private string shareMessage = "";
    private Action? confirmAction;
    private string confirmText = "";
    private bool openConfirm;

    public MainWindow(Plugin plugin)
        : base("AetherGlyph###AetherGlyphMain")
    {
        this.plugin = plugin;
        this.roleChosen = plugin.Config.RememberRole;
        this.SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(430, 420),
            MaximumSize = new Vector2(1400, 1400),
        };
        this.Size = new Vector2(480, 720);
        this.SizeCondition = ImGuiCond.FirstUseEver;
    }

    private Configuration Config => this.plugin.Config;

    private Roller Roller => this.plugin.Roller;

    public override void OnClose() => this.Config.Save();

    public override void Draw()
    {
        this.windowSize = ImGui.GetWindowSize();
        if (!this.roleChosen)
        {
            this.DrawRoleChooser();
            return;
        }

        this.DrawRoleBar();
        if (this.Config.Role == 1) this.DrawGm();
        else this.DrawPlayer();

        this.DrawSayConfirmation();
        if (DateTime.UtcNow - this.lastSave > TimeSpan.FromSeconds(15))
        {
            this.lastSave = DateTime.UtcNow;
            this.Config.Save();
        }
    }

    private void DrawPlayer()
    {
        this.DrawCharacterPicker();
        var c = this.Config.ActiveCharacter;
        this.DrawPools(c);
        ImGui.Separator();

        if (ImGui.BeginTabBar("##tabs"))
        {
            Tab("Jet", () => this.DrawRollTab(c));
            Tab("Fiche", () => this.DrawSheetTab(c));
            Tab("Règles", this.DrawRulesTab);
            Tab("Réglages", this.DrawSettingsTab);
            ImGui.EndTabBar();
        }

        c.Clamp();
    }

    // ---------------------------------------------------------------- en-tête

    private void DrawCharacterPicker()
    {
        var chars = this.Config.Characters;
        var active = this.Config.ActiveCharacter;
        ImGui.SetNextItemWidth(220);
        if (ImGui.BeginCombo("##perso", active.Name))
        {
            for (var i = 0; i < chars.Count; i++)
            {
                if (ImGui.Selectable($"{chars[i].Name}##p{i}", i == this.Config.Active))
                {
                    this.Config.Active = i;
                    this.skillIndex = 0;
                }
            }

            ImGui.EndCombo();
        }

        ImGui.SameLine();
        if (ImGui.Button("Nouveau"))
        {
            chars.Add(new Character());
            this.Config.Active = chars.Count - 1;
            this.skillIndex = 0;
        }

        ImGui.SameLine();
        if (ImGui.Button("Importer un code"))
        {
            if (ShareCode.TryDecode(ImGui.GetClipboardText(), out var imported, out var error))
            {
                chars.Add(imported.Sheet);
                this.Config.Active = chars.Count - 1;
                this.skillIndex = 0;
                this.shareMessage = $"Fiche importée : {imported.Sheet.Name}.";
                this.Config.Save();
            }
            else
            {
                this.shareMessage = error;
            }
        }

        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Ajoute comme nouvelle fiche le code de fiche (AEG1:…) copié dans le presse-papiers.");
        if (this.shareMessage.Length > 0 && ImGui.IsItemHovered()) ImGui.SetTooltip(this.shareMessage);

        ImGui.SameLine();
        var canDelete = chars.Count > 1 && ImGui.GetIO().KeyCtrl && this.Roller.Pending == null;
        ImGui.BeginDisabled(!canDelete);
        if (ImGui.Button("Supprimer"))
        {
            chars.RemoveAt(this.Config.Active);
            this.Config.Active = 0;
            this.skillIndex = 0;
        }

        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip("Maintiens Ctrl pour supprimer cette fiche.");
    }

    private void DrawPools(Character c)
    {
        var state = c.EmptyPools();
        ImGui.TextColored(state == 0 ? Green : state == 1 ? Gold : Red, c.StateLabel);
        ImGui.SameLine();
        ImGui.TextColored(Soft, $"· Rang {c.Rank} · Effort {c.Effort} · Armure {c.Armor}");

        for (var i = 0; i < 3; i++)
        {
            ImGui.PushID(i);
            if (ImGui.Button("-", new Vector2(26, 0))) c.Cur[i]--;
            ImGui.SameLine();
            if (ImGui.Button("+", new Vector2(26, 0)))
            {
                if (c.Cur[i] < c.Max[i])
                {
                    c.Cur[i]++;
                    if (this.Roller.RecoveryPoints > 0) this.Roller.RecoveryPoints--;
                }
            }

            ImGui.SameLine();
            var frac = c.Max[i] > 0 ? (float)c.Cur[i] / c.Max[i] : 0f;
            ImGui.PushStyleColor(ImGuiCol.PlotHistogram, PoolColors[i]);
            ImGui.ProgressBar(frac, new Vector2(-1, 0), $"{Rules.PoolNames[i]}  {c.Cur[i]} / {c.Max[i]}   (Maîtrise {c.Edge[i]})");
            ImGui.PopStyleColor();
            ImGui.PopID();
        }

        if (ImGui.SmallButton("Annoncer mes Réserves au MJ"))
            this.SendOrConfirm(ShareCode.StateTag(c, true), () => this.Roller.SayState(c));
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Écrit tes Réserves dans le canal : le plugin du MJ met ta fiche à jour.\nUtile après des dégâts, un soin ou une récupération, quand il n'y a pas eu de jet.");

        if (this.Roller.RecoveryPoints > 0)
        {
            ImGui.TextColored(Green, $"{this.Roller.RecoveryPoints} points de récupération à répartir avec les boutons +");
            ImGui.SameLine();
            if (ImGui.SmallButton("Terminé")) this.Roller.RecoveryPoints = 0;
        }
    }

    // ---------------------------------------------------------------- onglet Jet

    private void DrawRollTab(Character c)
    {
        var p = this.plan;
        var roller = this.Roller;

        if (roller.DetectedDifficulty is { } detected)
        {
            p.GmDifficulty = detected;
            p.IncomingDamage = detected;
            roller.DetectedDifficulty = null;
            if (roller.DetectedMode is { } mode)
            {
                if (mode == 1 && p.Mode != 1) p.Pool = Rules.AttackPool(c.Poste);
                if (mode == 2 && p.Mode != 2) p.Pool = 1;
                p.Mode = mode;
            }

            if (roller.DetectedPool is { } pool) p.Pool = pool;
            if (roller.DetectedDamage is { } incoming) p.IncomingDamage = incoming;
        }

        ImGui.SetNextItemWidth(-1);
        ImGui.InputTextWithHint("##action", "Ce que tu fais (facultatif) : « Yselle force la porte gelée »", ref p.Action, 200);

        ImGui.TextColored(Crystal, "Type de jet");
        var oldMode = p.Mode;
        for (var i = 0; i < 3; i++)
        {
            if (i > 0) ImGui.SameLine();
            ImGui.RadioButton($"{Rules.ModeNames[i]}##mode", ref p.Mode, i);
        }

        if (p.Mode != oldMode)
        {
            if (p.Mode == 1) p.Pool = Rules.AttackPool(c.Poste);
            if (p.Mode == 2) p.Pool = 1;
            p.IncomingDamage = p.GmDifficulty;
        }

        var oldLevel = p.GmDifficulty;
        var levelWord = p.Mode == 0 ? "Difficulté" : "Niveau";
        ImGui.TextColored(Crystal, p.Mode switch
        {
            1 => "Niveau de la cible (annoncé par le MJ)",
            2 => "Niveau de l'attaquant (annoncé par le MJ)",
            _ => "Difficulté annoncée par le MJ",
        });
        ImGui.SetNextItemWidth(-1);
        ImGui.SliderInt("##diff", ref p.GmDifficulty, 0, 10, $"{levelWord} %d  (seuil {p.GmDifficulty * 3})");
        if (p.GmDifficulty != oldLevel) p.IncomingDamage = p.GmDifficulty;
        if (roller.DetectedFrom.Length > 0)
            ImGui.TextColored(Soft, $"Dernière Difficulté lue dans le chat : {roller.DetectedFrom}");

        ImGui.TextColored(Crystal, "Réserve");
        for (var i = 0; i < 3; i++)
        {
            if (i > 0) ImGui.SameLine();
            ImGui.RadioButton(Rules.PoolNames[i], ref p.Pool, i);
        }

        p.WeaponDamage = c.WeaponDamage;
        if (p.Mode == 1)
        {
            ImGui.TextColored(Soft, $"Ta Vocation ({c.Poste}) attaque avec {Rules.PoolNames[Rules.AttackPool(c.Poste)]}, quelle que soit l'arme décrite.");
            ImGui.SetNextItemWidth(110);
            ImGui.InputInt("Autres dégâts bonus", ref this.manualBonus);
            this.manualBonus = Math.Clamp(this.manualBonus, 0, 30);
            Help("Bonus qui ne sont pas dans les cases à cocher de ta fiche :\npouvoir d'un allié, Éclat, situation…");
        }
        else if (p.Mode == 2)
        {
            ImGui.TextColored(Soft, "Célérité : esquiver · Puissance : parer · Éther : résister à un sort");
            ImGui.SetNextItemWidth(110);
            ImGui.InputInt("Dégâts de l'attaque", ref p.IncomingDamage);
            p.IncomingDamage = Math.Clamp(p.IncomingDamage, 0, 30);
            Help("Un ennemi inflige son Niveau en dégâts, un boss son Niveau + 2.\nSi le jet rate, ces dégâts moins ton Armure sont retirés de tes Réserves.");
        }

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Facilités (−1 cran chacune)");

        // Compétence : une seule par jet.
        if (this.skillIndex > c.Skills.Count) this.skillIndex = 0;
        var skillLabel = this.skillIndex == 0 ? "Aucune compétence" : SkillLabel(c.Skills[this.skillIndex - 1]);
        ImGui.SetNextItemWidth(-1);
        if (ImGui.BeginCombo("##skill", skillLabel))
        {
            if (ImGui.Selectable("Aucune compétence", this.skillIndex == 0)) this.skillIndex = 0;
            for (var i = 0; i < c.Skills.Count; i++)
            {
                if (c.Skills[i].Name.Trim().Length == 0) continue;
                if (ImGui.Selectable($"{SkillLabel(c.Skills[i])}##s{i}", this.skillIndex == i + 1)) this.skillIndex = i + 1;
            }

            ImGui.EndCombo();
        }

        if (this.skillIndex == 0)
        {
            p.SkillName = "";
            p.SkillSteps = 0;
        }
        else
        {
            var s = c.Skills[this.skillIndex - 1];
            p.SkillName = s.Name.Trim();
            p.SkillSteps = s.Level >= 2 ? 2 : 1;
        }

        var asset1 = this.manualAssets >= 1;
        var asset2 = this.manualAssets >= 2;
        ImGui.Checkbox("Atout", ref asset1);
        ImGui.SameLine();
        ImGui.Checkbox("Second atout", ref asset2);
        ImGui.SameLine();
        ImGui.TextColored(Soft, "(bon outil, aide, terrain)");
        this.manualAssets = (asset1 ? 1 : 0) + (asset2 ? 1 : 0);

        this.DrawModifierChecks(c, p);

        p.EffortSteps = Math.Clamp(p.EffortSteps, 0, c.Effort);
        p.EffortDamage = Math.Clamp(p.EffortDamage, 0, c.Effort - p.EffortSteps);
        ImGui.SetNextItemWidth(200);
        ImGui.SliderInt("Effort : crans", ref p.EffortSteps, 0, c.Effort);
        p.EffortDamage = Math.Clamp(p.EffortDamage, 0, c.Effort - p.EffortSteps);
        if (c.Effort - p.EffortSteps > 0 || p.EffortDamage > 0)
        {
            ImGui.SetNextItemWidth(200);
            ImGui.SliderInt("Effort : +3 dégâts", ref p.EffortDamage, 0, Math.Max(0, c.Effort - p.EffortSteps));
        }

        ImGui.SetNextItemWidth(110);
        ImGui.InputInt("Autres facilités", ref this.manualEases);
        this.manualEases = Math.Clamp(this.manualEases, 0, 6);
        Help("Ce qui n'est pas dans les cases à cocher : Éclat, pouvoir d'un allié…");

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Handicaps (+1 cran chacun)");
        var weak = c.Weakness.Trim().Length > 0 ? $"Point faible : {c.Weakness.Trim()}" : "Point faible";
        ImGui.Checkbox(weak, ref p.WeakPoint);
        ImGui.SetNextItemWidth(110);
        ImGui.InputInt("Autres handicaps", ref p.OtherHindrances);
        p.OtherHindrances = Math.Clamp(p.OtherHindrances, 0, 6);
        Help("Blessure, mauvaise posture…");

        ImGui.Spacing();
        ImGui.SetNextItemWidth(110);
        ImGui.InputInt($"Autre coût ({Rules.PoolNames[p.Pool]})", ref this.manualCost);
        this.manualCost = Math.Clamp(this.manualCost, 0, 20);
        Help("Coût d'une aptitude qui n'est pas dans les cases à cocher.");

        // Récapitulatif
        var warnings = this.ApplyModifiers(c, p);
        p.Compute(c);
        ImGui.Separator();
        var auto = p.FinalDifficulty <= 0;
        var impossible = p.Threshold > 20;
        var cantPay = p.Cost > c.Cur[p.Pool];
        var summary = p.FinalDifficulty == p.GmDifficulty ? $"{levelWord} {p.GmDifficulty}" : $"{levelWord} {p.GmDifficulty} → Diff {p.FinalDifficulty}";
        if (auto) summary += " · réussite automatique";
        else summary += $" · seuil {p.Threshold}";
        if (!auto && !impossible) summary += $" · {(21 - p.Threshold) * 5} % de chances";
        ImGui.TextColored(Gold, summary);
        if (p.Mode == 1)
        {
            var detail = $"arme {p.WeaponDamage}";
            if (p.EffortDamage > 0) detail += $" + Effort {p.EffortDamage * 3}";
            if (p.BonusDamage > 0) detail += $" + bonus {p.BonusDamage}";
            ImGui.TextColored(Gold, $"Si ça touche : {p.AttackDamage(0)} dégâts ({detail}), moins l'Armure de la cible. 17 à 20 : +1 à +4.");
        }
        else if (p.Mode == 2)
        {
            ImGui.TextColored(Gold, $"Si ça rate : {p.IncomingDamage} − {c.Armor} d'Armure = {Math.Max(0, p.IncomingDamage - c.Armor)} points perdus, retirés de la fiche.");
        }

        if (p.Cost > 0)
            ImGui.TextColored(cantPay ? Red : Soft, $"Coût : {p.Cost} {Rules.PoolNames[p.Pool]} (il en restera {c.Cur[p.Pool] - p.Cost})");
        foreach (var w in warnings) ImGui.TextColored(Soft, w);
        if (impossible) ImGui.TextColored(Red, "Seuil au-dessus de 20 : il faut baisser la Difficulté avant de lancer.");
        if (cantPay) ImGui.TextColored(Red, "Pas assez de points dans cette Réserve.");
        if (c.Weakened) ImGui.TextColored(Gold, "Affaibli : l'Effort coûte 1 de plus par niveau, 17 à 20 ne donne que +1 dégât.");

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Canal de l'annonce et du résultat");
        this.DrawChannelPicker();

        var pending = roller.Pending;
        ImGui.BeginDisabled(pending != null || impossible || cantPay);
        var label = auto ? $"Annoncer dans « {roller.Channel.Label} »" : $"Lancer le d20 dans « {roller.Channel.Label} »";
        if (ImGui.Button(label, new Vector2(-1, 34)))
        {
            var sent = new RollPlan
            {
                Action = p.Action, Mode = p.Mode, WeaponDamage = p.WeaponDamage, BonusDamage = p.BonusDamage,
                IncomingDamage = p.IncomingDamage, Pool = p.Pool, GmDifficulty = p.GmDifficulty, SkillName = p.SkillName, SkillSteps = p.SkillSteps,
                Assets = p.Assets, EffortSteps = p.EffortSteps, EffortDamage = p.EffortDamage, OtherEases = p.OtherEases,
                WeakPoint = p.WeakPoint, OtherHindrances = p.OtherHindrances, AbilityCost = p.AbilityCost, Extras = [.. p.Extras],
            };
            this.SendOrConfirm(sent.AnnouncePreview(c), () =>
            {
                roller.RollAction(c, sent);
                p.EffortSteps = 0;
                p.EffortDamage = 0;
                this.manualCost = 0;
                this.checkedMods.RemoveWhere(m => m.Cost > 0);
            });
        }

        ImGui.EndDisabled();

        this.DrawPending();
        this.DrawLastResult();

        if (ImGui.CollapsingHeader("Dégâts reçus"))
        {
            ImGui.SetNextItemWidth(110);
            ImGui.InputInt("Dégâts", ref this.damage);
            this.damage = Math.Clamp(this.damage, 0, 99);
            ImGui.SameLine();
            ImGui.Checkbox("Armure ignorée", ref this.ignoreArmor);
            var taken = Math.Max(0, this.damage - (this.ignoreArmor ? 0 : c.Armor));
            if (ImGui.Button($"Encaisser {taken} (Puissance, puis Célérité, puis Éther)"))
            {
                c.TakeDamage(taken);
                this.Config.Save();
            }
        }

        if (ImGui.CollapsingHeader("Récupération"))
        {
            ImGui.TextColored(Soft, $"1d6 + Rang {c.Rank}, à répartir entre les Réserves. Quatre jets par jour.");
            for (var i = 0; i < 4; i++)
            {
                ImGui.PushID(100 + i);
                ImGui.Checkbox("##done", ref c.Recoveries[i]);
                ImGui.SameLine();
                ImGui.BeginDisabled(c.Recoveries[i] || roller.Pending != null);
                if (ImGui.Button($"Lancer : {Rules.RecoveryNames[i]}"))
                {
                    var slot = i;
                    this.SendOrConfirm($"Jet de récupération ({Rules.RecoveryNames[slot].ToLowerInvariant()})", () => roller.RollRecovery(c, slot));
                }
                ImGui.EndDisabled();
                ImGui.PopID();
            }

            if (ImGui.Button("Nouvelle journée (les quatre jets reviennent)"))
            {
                Array.Clear(c.Recoveries);
                c.PowerUsed = false;
            }
        }

        if (ImGui.CollapsingHeader("Historique"))
        {
            foreach (var h in roller.History)
            {
                var color = h.Success switch { true => Green, false => Red, _ => Soft };
                ImGui.PushStyleColor(ImGuiCol.Text, color);
                ImGui.TextWrapped($"{h.Time:HH:mm} {h.Who} : {h.Text}");
                ImGui.PopStyleColor();
            }
        }
    }

    /// <summary>Cases à cocher des maîtrises, outils et aptitudes de la fiche qui s'appliquent à ce type de jet.</summary>
    private void DrawModifierChecks(Character c, RollPlan p)
    {
        this.checkedMods.RemoveWhere(m => !c.Modifiers.Contains(m));
        var any = false;
        for (var i = 0; i < c.Modifiers.Count; i++)
        {
            var m = c.Modifiers[i];
            if (m.Name.Trim().Length == 0 || !m.AppliesTo(p.Mode)) continue;
            if (!any)
            {
                ImGui.Spacing();
                ImGui.TextColored(Crystal, "Maîtrises, outils et aptitudes de la fiche");
                any = true;
            }

            var on = this.checkedMods.Contains(m);
            var summary = m.Summary();
            var label = $"{m.Name.Trim()}{(summary.Length > 0 ? $" ({summary})" : "")}##mod{i}";
            if (ImGui.Checkbox(label, ref on))
            {
                if (on) this.checkedMods.Add(m);
                else this.checkedMods.Remove(m);
            }

            ImGui.SameLine();
            ImGui.TextColored(Soft, Rules.ModifierKinds[m.Kind].ToLowerInvariant());
        }

        if (!any) ImGui.TextColored(Soft, "Aucune facilité de la fiche pour ce type de jet (onglet Fiche pour en ajouter).");
        ImGui.Spacing();
    }

    /// <summary>Additionne les cases cochées et les saisies libres dans le plan, selon les limites du livre.</summary>
    private System.Collections.Generic.List<string> ApplyModifiers(Character c, RollPlan p)
    {
        var warnings = new System.Collections.Generic.List<string>();
        var assets = this.manualAssets;
        var eases = this.manualEases;
        var bonus = this.manualBonus;
        var cost = this.manualCost;
        var trainings = p.SkillSteps > 0 ? 1 : 0;
        p.Extras.Clear();
        // Bouclier tenu en main : un cran en défense de Puissance ou de Célérité, rien contre les sorts.
        if (c.Shield && p.Mode == 2 && p.Pool != 2)
        {
            eases++;
            p.Extras.Add("Bouclier");
        }

        foreach (var m in c.Modifiers)
        {
            if (!this.checkedMods.Contains(m) || !m.AppliesTo(p.Mode)) continue;
            var name = m.Name.Trim();
            switch (m.Kind)
            {
                case 0:
                    trainings++;
                    if (m.Steps > p.SkillSteps)
                    {
                        p.SkillSteps = m.Steps;
                        p.SkillName = name;
                    }

                    break;
                case 1:
                    assets += Math.Max(1, m.Steps);
                    p.Extras.Add(name);
                    break;
                default:
                    eases += m.Steps;
                    p.Extras.Add(name);
                    break;
            }

            bonus += m.Damage;
            cost += m.Cost;
        }

        if (trainings > 1) warnings.Add($"Une seule compétence par jet : seule « {p.SkillName} » compte.");
        if (assets > 2) warnings.Add("Deux atouts au maximum par jet : les autres ne comptent pas.");
        p.Assets = Math.Min(2, assets);
        p.OtherEases = eases;
        p.BonusDamage = p.Mode == 1 ? bonus : 0;
        p.AbilityCost = cost;
        return warnings;
    }

    /// <summary>Choix du canal, avec l'avertissement du /dire.</summary>
    private void DrawChannelPicker()
    {
        var cfg = this.Config;
        ImGui.SetNextItemWidth(-1);
        ImGui.BeginDisabled(this.Roller.Pending != null);
        if (ImGui.BeginCombo("##canal", this.Roller.Channel.Label))
        {
            for (var i = 0; i < Roller.Channels.Length; i++)
            {
                if (ImGui.Selectable(Roller.Channels[i].Label, i == cfg.Channel))
                {
                    cfg.Channel = i;
                    cfg.Save();
                }
            }

            ImGui.EndCombo();
        }

        ImGui.EndDisabled();
        if (this.Roller.Channel.IsPublic)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, Red);
            ImGui.TextWrapped("Attention : /dire est public. Tous les joueurs à portée, même hors de la table, verront l'annonce et le résultat. Une confirmation sera demandée à chaque envoi.");
            ImGui.PopStyleColor();
        }
    }

    /// <summary>Exécute l'envoi, ou demande d'abord confirmation si le canal est public (/dire).</summary>
    private void SendOrConfirm(string what, Action send)
    {
        if (!this.Roller.Channel.IsPublic)
        {
            send();
            return;
        }

        this.confirmAction = send;
        this.confirmText = what;
        this.openConfirm = true;
    }

    private void DrawSayConfirmation()
    {
        const string Id = "Envoyer en /dire ?###AetherGlyphConfirmDire";
        if (this.openConfirm)
        {
            this.openConfirm = false;
            ImGui.OpenPopup(Id);
        }

        if (!ImGui.BeginPopupModal(Id, ImGuiWindowFlags.AlwaysAutoResize)) return;
        ImGui.TextColored(Red, "/dire est un canal public.");
        ImGui.PushTextWrapPos(420);
        ImGui.TextUnformatted("Tous les joueurs à portée verront ce message et le résultat du dé :");
        ImGui.Spacing();
        ImGui.TextColored(Gold, this.confirmText);
        ImGui.PopTextWrapPos();
        ImGui.Spacing();
        if (ImGui.Button("Envoyer en /dire", new Vector2(190, 0)))
        {
            // Le canal a pu changer ou un jet partir entre-temps : on ne lance que si c'est toujours valable.
            if (this.Roller.Pending == null) this.confirmAction?.Invoke();
            this.confirmAction = null;
            ImGui.CloseCurrentPopup();
        }

        ImGui.SameLine();
        if (ImGui.Button("Annuler", new Vector2(190, 0)))
        {
            this.confirmAction = null;
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }

    private void DrawPending()
    {
        var pending = this.Roller.Pending;
        if (pending == null) return;
        ImGui.Spacing();
        ImGui.TextColored(Gold, "En attente du résultat du dé dans le chat…");
        ImGui.TextColored(Soft, "S'il n'est pas lu tout seul, saisis-le :");
        ImGui.SetNextItemWidth(110);
        ImGui.InputInt("##manual", ref this.manualRoll);
        this.manualRoll = Math.Clamp(this.manualRoll, 1, pending.Max);
        ImGui.SameLine();
        if (ImGui.Button("Valider")) this.Roller.Resolve(this.manualRoll);
        ImGui.SameLine();
        if (ImGui.Button("Annuler le jet")) this.Roller.Cancel();
    }

    private void DrawLastResult()
    {
        var last = this.Roller.Last;
        if (last == null) return;
        ImGui.Spacing();
        var color = last.Success switch { true => Green, false => Red, _ => Crystal };
        ImGui.PushStyleColor(ImGuiCol.Text, color);
        ImGui.TextWrapped(last.Text);
        ImGui.PopStyleColor();
        ImGui.Spacing();
    }

    private static string SkillLabel(Skill s) => s.Level >= 2 ? $"{s.Name.Trim()} (spécialisé, −2)" : $"{s.Name.Trim()} (entraîné, −1)";

    private static void Help(string text)
    {
        ImGui.SameLine();
        ImGui.TextDisabled("(?)");
        if (ImGui.IsItemHovered()) ImGui.SetTooltip(text);
    }

    // ---------------------------------------------------------------- onglet Fiche

    private void DrawSheetTab(Character c)
    {
        const float W = 260;

        ImGui.TextColored(Crystal, "Identité");
        Text("Nom", ref c.Name, W);
        ImGui.PushStyleColor(ImGuiCol.Text, Gold);
        ImGui.TextWrapped($"Je suis un·e {c.Type} {(c.Descriptor.Trim().Length > 0 ? c.Descriptor.Trim() : "[Tempérament]")} qui {(c.Concept.Trim().Length > 0 ? c.Concept.Trim() : "[Vocation]")}.");
        ImGui.PopStyleColor();
        Pick("Voie", ref c.Type, Rules.Types, W);
        ImGui.SameLine();
        if (ImGui.SmallButton("Réserves de départ"))
        {
            var idx = Array.IndexOf(Rules.Types, c.Type);
            if (idx >= 0)
            {
                var start = Rules.TypeStart[idx];
                for (var i = 0; i < 3; i++)
                {
                    c.Max[i] = start.Pools[i];
                    c.Cur[i] = start.Pools[i];
                    c.Edge[i] = start.Edge == i ? 1 : 0;
                }
            }
        }

        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Remet les Réserves et la Maîtrise aux valeurs de départ de la Voie.\nAjoute ensuite le +2 du Tempérament et tes 6 points libres.");
        ImGui.SetNextItemWidth(W);
        if (ImGui.BeginCombo("Tempérament", c.Descriptor))
        {
            foreach (var d in Rules.Descriptors)
            {
                if (ImGui.Selectable($"{d.Name}  (+2 {d.Pool}, {d.Skill}, faible en {d.Weakness})"))
                {
                    c.Descriptor = d.Name;
                    if (c.Weakness.Trim().Length == 0) c.Weakness = d.Weakness;
                    if (!c.Skills.Exists(s => s.Name.Trim().Equals(d.Skill, StringComparison.OrdinalIgnoreCase)))
                        c.Skills.Add(new Skill { Name = d.Skill, Level = 1 });
                }
            }

            ImGui.EndCombo();
        }

        Text("Tempérament (accordé)", ref c.Descriptor, W);
        Text("Peuple", ref c.Peuple, W);
        ImGui.SetNextItemWidth(110);
        ImGui.InputInt("Rang", ref c.Rank);
        ImGui.SameLine();
        ImGui.SetNextItemWidth(110);
        ImGui.InputInt("XP", ref c.Xp);
        c.Xp = Math.Max(0, c.Xp);

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Réserves");
        if (ImGui.BeginTable("##pools", 4, ImGuiTableFlags.SizingFixedFit))
        {
            ImGui.TableSetupColumn("Réserve");
            ImGui.TableSetupColumn("Actuel");
            ImGui.TableSetupColumn("Max");
            ImGui.TableSetupColumn("Maîtrise");
            ImGui.TableHeadersRow();
            for (var i = 0; i < 3; i++)
            {
                ImGui.PushID(200 + i);
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.TextUnformatted(Rules.PoolNames[i]);
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(100);
                ImGui.InputInt("##cur", ref c.Cur[i]);
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(100);
                ImGui.InputInt("##max", ref c.Max[i]);
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(100);
                ImGui.InputInt("##edge", ref c.Edge[i]);
                ImGui.PopID();
            }

            ImGui.EndTable();
        }

        ImGui.SetNextItemWidth(110);
        ImGui.InputInt("Effort", ref c.Effort);

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Équipement");
        Text("Arme", ref c.Weapon, W);
        ImGui.SetNextItemWidth(110);
        ImGui.InputInt("Dégâts de l'arme", ref c.WeaponDamage);
        ImGui.SetNextItemWidth(110);
        ImGui.InputInt("Armure", ref c.Armor);
        c.Armor = Math.Clamp(c.Armor, 0, 9);
        ImGui.Checkbox("Tenue plus lourde que ce que ma Voie permet", ref c.OverArmored);
        ImGui.Checkbox("Je porte un bouclier", ref c.Shield);
        Help("Une main : pas avec une arme lourde, un arc ou un catalyseur. Réservé aux Vocations\n« En première ligne » et « Au corps à corps » armées d'une arme légère ou moyenne.\nTes défenses de Puissance et de Célérité sont facilitées d'un cran, compté tout seul au jet.\nIl ne protège pas des sorts (défense d'Éther).");
        Text("Éclat 1", ref c.Eclat1, W);
        Text("Éclat 2", ref c.Eclat2, W);

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Compétences");
        var remove = -1;
        for (var i = 0; i < c.Skills.Count; i++)
        {
            ImGui.PushID(300 + i);
            var s = c.Skills[i];
            ImGui.SetNextItemWidth(200);
            ImGui.InputText("##name", ref s.Name, 60);
            ImGui.SameLine();
            var specialised = s.Level >= 2;
            if (ImGui.RadioButton("Entraîné", !specialised)) s.Level = 1;
            ImGui.SameLine();
            if (ImGui.RadioButton("Spécialisé", specialised)) s.Level = 2;
            ImGui.SameLine();
            if (ImGui.SmallButton("x")) remove = i;
            ImGui.PopID();
        }

        if (remove >= 0)
        {
            c.Skills.RemoveAt(remove);
            this.skillIndex = 0;
        }

        if (ImGui.Button("+ Compétence")) c.Skills.Add(new Skill());

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Facilités cochables au jet");
        ImGui.TextColored(Soft, "Maîtrises d'attaque et de défense, outils, aptitudes, signature : tout ce que tu veux cocher avant de lancer.");
        var removeMod = -1;
        if (c.Modifiers.Count > 0 && ImGui.BeginTable("##mods", 7, ImGuiTableFlags.SizingFixedFit))
        {
            ImGui.TableSetupColumn("Nom");
            ImGui.TableSetupColumn("Type");
            ImGui.TableSetupColumn("Pour");
            ImGui.TableSetupColumn("Crans");
            ImGui.TableSetupColumn("Dégâts");
            ImGui.TableSetupColumn("Coût");
            ImGui.TableSetupColumn("##x");
            ImGui.TableHeadersRow();
            for (var i = 0; i < c.Modifiers.Count; i++)
            {
                var m = c.Modifiers[i];
                ImGui.PushID(400 + i);
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(170);
                ImGui.InputText("##n", ref m.Name, 60);
                ImGui.TableNextColumn();
                PickIndex("##k", ref m.Kind, Rules.ModifierKinds, 115);
                ImGui.TableNextColumn();
                PickIndex("##m", ref m.Mode, Rules.ModifierModes, 90);
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(42);
                ImGui.InputInt("##s", ref m.Steps, 0);
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(42);
                ImGui.InputInt("##d", ref m.Damage, 0);
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(42);
                ImGui.InputInt("##c", ref m.Cost, 0);
                ImGui.TableNextColumn();
                if (ImGui.SmallButton("x")) removeMod = i;
                ImGui.PopID();
            }

            ImGui.EndTable();
        }

        if (removeMod >= 0) c.Modifiers.RemoveAt(removeMod);
        if (ImGui.Button("+ Facilité")) c.Modifiers.Add(new Modifier { Name = "Nouvelle facilité" });
        Help("Entraînement : compte comme la compétence du jet (une seule par jet).\nAtout : outil, aide, terrain (deux par jet).\nAptitude : tout le reste, sans limite.\nLe coût se paie dans la Réserve du jet.");
        Text("Point faible", ref c.Weakness, W);

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Aptitudes de Voie");
        ImGui.InputTextMultiline("##typeab", ref c.TypeAbilities, 1000, new Vector2(-1, 60));
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("2 aptitudes au choix au Rang 1, puis 1 de plus aux Rangs 3 et 5.");

        ImGui.Spacing();
        this.DrawVocation(c, W);

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Progrès du Rang (4 XP chacun)");
        for (var i = 0; i < 4; i++)
        {
            if (i > 0) ImGui.SameLine();
            ImGui.Checkbox(Rules.ProgressNames[i], ref c.Progress[i]);
        }

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Notes");
        ImGui.InputTextMultiline("##notes", ref c.Notes, 2000, new Vector2(-1, 70));

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Partager avec le MJ");
        if (ImGui.Button("Copier le code de ma fiche"))
        {
            var owner = Plugin.PlayerState.IsLoaded ? Plugin.PlayerState.CharacterName : "";
            if (owner.Length == 0)
            {
                this.shareMessage = "Connecte-toi à ton personnage avant de créer le code : il porte ton nom en jeu.";
            }
            else
            {
                var code = ShareCode.Export(c, owner);
                ImGui.SetClipboardText(code);
                this.shareMessage = $"Code copié ({code.Length} caractères). Colle-le au MJ en message privé Discord."
                    + (code.Length > 2000 ? " Il dépasse 2000 caractères : Discord l'enverra en fichier, le MJ devra en copier tout le contenu." : "");
            }
        }

        Help("Le code contient toute ta fiche sauf tes notes.\nLe MJ l'importe dans son onglet Joueurs.\nRenvoie-le quand ta fiche change (Rang, compétences, équipement).\n\nRien n'est envoyé nulle part : le code est seulement copié, c'est toi qui le donnes au MJ.");
        if (this.shareMessage.Length > 0)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, Soft);
            ImGui.TextWrapped(this.shareMessage);
            ImGui.PopStyleColor();
        }

        ImGui.Spacing();
        if (ImGui.Button("Copier la fiche (format Discord)")) ImGui.SetClipboardText(c.ToDiscord());
        ImGui.SameLine();
        if (ImGui.Button("Enregistrer")) this.Config.Save();
    }

    /// <summary>La Vocation : une des 46 du livre ou sur mesure, avec sa manière, sa signature, son grand pouvoir et ses techniques.</summary>
    private void DrawVocation(Character c, float w)
    {
        ImGui.TextColored(Crystal, "Vocation");
        var origin = Vocations.Normalize(c.VocationOrigin);
        var known = Vocations.Find(origin);
        var preview = known != null ? $"… {known.Phrase}" : origin.Length > 0 ? origin : "Choisir une Vocation";
        ImGui.SetNextItemWidth(-1);
        if (ImGui.BeginCombo("##vocation", preview))
        {
            for (var mi = 0; mi < Vocations.Manners.Length; mi++)
            {
                var m = Vocations.Manners[mi];
                ImGui.TextColored(Gold, $"{m.Name} · attaque en {Rules.PoolNames[m.Pool]}");
                foreach (var v in Vocations.All)
                {
                    if (v.Manner != mi) continue;
                    if (ImGui.Selectable($"… {v.Phrase}{(v.Job.Length > 0 ? $"   ({v.Job})" : "")}", known == v)) Vocations.Apply(c, v);
                    if (ImGui.IsItemHovered())
                        Tooltip($"Signature : {v.Signature}. {EffectOf(Rules.Traits, v.Signature)}\n\nGrand pouvoir : {v.Power}. {EffectOf(Rules.Powers, v.Power)}");
                }
            }

            ImGui.TextColored(Gold, "Composer la tienne");
            if (ImGui.Selectable(Vocations.Custom, origin == Vocations.Custom)) c.VocationOrigin = Vocations.Custom;
            if (ImGui.IsItemHovered())
                Tooltip("Choisis une manière de se battre, puis la signature et le grand pouvoir de n'importe quelle Vocation.");
            ImGui.EndCombo();
        }

        Text("Ma phrase : qui…", ref c.Concept, w);
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Tu peux reformuler : « qui commande un familier » devient « qui commande un drone de Solution Neuf ».\nLes capacités et les chiffres ne changent pas.");

        var names = Vocations.MannerNames();
        var manner = Vocations.MannerIndex(c.Poste);
        ImGui.SetNextItemWidth(w);
        if (ImGui.BeginCombo("Manière de se battre", manner >= 0 ? names[manner] : c.Poste))
        {
            for (var i = 0; i < names.Length; i++)
            {
                if (ImGui.Selectable($"{names[i]}  (attaque en {Rules.PoolNames[Vocations.Manners[i].Pool]})", i == manner))
                {
                    c.Poste = names[i];
                    if (known != null && known.Manner != i) c.VocationOrigin = Vocations.Custom;
                }

                if (ImGui.IsItemHovered()) Tooltip(Vocations.Manners[i].Role);
            }

            ImGui.EndCombo();
        }

        manner = Vocations.MannerIndex(c.Poste);
        if (manner >= 0)
            ImGui.TextColored(Soft, $"{Vocations.Manners[manner].Role} J'attaque en {Rules.PoolNames[Vocations.Manners[manner].Pool]}.");

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Capacité signature (Rang 1)");
        var before = c.TraitCatalog;
        Catalog("Signature", ref c.TraitCatalog, Rules.Traits, w);
        Text("Mon nom pour la signature", ref c.TraitName, w);
        ImGui.InputTextMultiline("##traitdesc", ref c.TraitDesc, 500, new Vector2(-1, 44));

        ImGui.TextColored(Crystal, "Grand pouvoir (Rang 3, une fois par scène)");
        var beforePower = c.PowerCatalog;
        Catalog("Grand pouvoir", ref c.PowerCatalog, Rules.Powers, w);
        Text("Mon nom pour le grand pouvoir", ref c.PowerName, w);
        ImGui.InputTextMultiline("##powerdesc", ref c.PowerDesc, 500, new Vector2(-1, 44));
        ImGui.Checkbox("Grand pouvoir utilisé cette scène", ref c.PowerUsed);
        if (c.Rank < 3) ImGui.TextColored(Soft, "Disponible à partir du Rang 3.");

        // Changer une capacité d'une Vocation du livre en fait une Vocation sur mesure.
        if (known != null && (before != c.TraitCatalog || beforePower != c.PowerCatalog)
            && (c.TraitCatalog != known.Signature || c.PowerCatalog != known.Power)) c.VocationOrigin = Vocations.Custom;

        // Les deux limites du chapitre 6.
        if (Vocations.NeedsSoin(c.TraitCatalog) && manner != 1)
            ImGui.TextColored(Red, $"{c.TraitCatalog} demande d'avoir Soin, donc la manière « Au chevet des autres ».");
        var needed = Vocations.RequiredSignature(c.PowerCatalog);
        if (needed.Length > 0 && !needed.Equals(c.TraitCatalog, StringComparison.OrdinalIgnoreCase))
            ImGui.TextColored(Red, $"{c.PowerCatalog} ne marche qu'avec la signature {needed}.");

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Techniques (Rangs 1, 2, 4 et 6)");
        ImGui.InputTextMultiline("##posteab", ref c.PosteAbilities, 1000, new Vector2(-1, 70));
        ImGui.BeginDisabled(manner < 0);
        if (ImGui.SmallButton($"Remplir selon ma manière et mon Rang ({c.Rank})")) c.PosteAbilities = Vocations.TechniquesText(manner, c.Rank);
        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled)) ImGui.SetTooltip("Remplace le texte par les techniques du livre débloquées à ton Rang.");
    }

    private static string EffectOf((string Name, string Effect)[] entries, string name)
    {
        foreach (var e in entries)
            if (e.Name == name) return e.Effect;
        return "";
    }

    private static void Text(string label, ref string value, float width)
    {
        ImGui.SetNextItemWidth(width);
        ImGui.InputText(label, ref value, 200);
    }

    private static void Pick(string label, ref string value, string[] options, float width)
    {
        ImGui.SetNextItemWidth(width);
        if (!ImGui.BeginCombo(label, value)) return;
        foreach (var o in options)
            if (ImGui.Selectable(o, o == value)) value = o;
        ImGui.EndCombo();
    }

    private static void PickIndex(string label, ref int value, string[] options, float width)
    {
        value = Math.Clamp(value, 0, options.Length - 1);
        ImGui.SetNextItemWidth(width);
        if (!ImGui.BeginCombo(label, options[value])) return;
        for (var i = 0; i < options.Length; i++)
            if (ImGui.Selectable(options[i], i == value)) value = i;
        ImGui.EndCombo();
    }

    private static void Catalog(string label, ref string value, (string Name, string Effect)[] entries, float width)
    {
        ImGui.SetNextItemWidth(width);
        if (ImGui.BeginCombo(label, value))
        {
            foreach (var e in entries)
            {
                if (ImGui.Selectable(e.Name, e.Name == value)) value = e.Name;
                if (ImGui.IsItemHovered()) Tooltip(e.Effect);
            }

            ImGui.EndCombo();
        }

        foreach (var e in entries)
        {
            if (e.Name != value) continue;
            ImGui.PushStyleColor(ImGuiCol.Text, Soft);
            ImGui.TextWrapped(e.Effect);
            ImGui.PopStyleColor();
        }
    }

    private static void Tooltip(string text)
    {
        ImGui.BeginTooltip();
        ImGui.PushTextWrapPos(380);
        ImGui.TextUnformatted(text);
        ImGui.PopTextWrapPos();
        ImGui.EndTooltip();
    }

    // ---------------------------------------------------------------- onglet Réglages

    private void DrawSettingsTab()
    {
        var cfg = this.Config;
        ImGui.TextColored(Crystal, "Canal des jets");
        this.DrawChannelPicker();
        ImGui.TextColored(Soft, "« Écho » n'est visible que de toi : pratique pour essayer.");

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Dé");
        ImGui.Checkbox("Utiliser le dé du jeu (/dice), que personne ne peut truquer", ref cfg.UseGameDice);
        ImGui.TextColored(Soft, "Décoché, ou en Écho : le plugin tire le dé lui-même et écrit le résultat.");
        ImGui.BeginDisabled(!cfg.UseGameDice);
        ImGui.Checkbox("Écrire Réussite / Échec dans le canal après le dé", ref cfg.PostVerdict);
        ImGui.Checkbox("Ajouter mes Réserves au résultat, pour la fiche du MJ", ref cfg.ShareState);
        ImGui.EndDisabled();

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Délai entre deux messages");
        ImGui.SetNextItemWidth(220);
        ImGui.SliderFloat("Canaux privés", ref cfg.SendDelay, 0.5f, 5f, "%.1f s");
        ImGui.SetNextItemWidth(220);
        ImGui.SliderFloat("/dire", ref cfg.SayDelay, 1f, 10f, "%.1f s");
        cfg.SendDelay = Math.Clamp(cfg.SendDelay, 0.5f, 5f);
        cfg.SayDelay = Math.Clamp(cfg.SayDelay, 1f, 10f);
        ImGui.TextColored(Soft, "Si le jeu répond « Impossible de dire plusieurs fois de suite », augmente le délai du /dire.");

        if (cfg.Role == 1)
        {
            var gm = cfg.Gm;
            gm.EmoteStyle = Math.Clamp(gm.EmoteStyle, 0, GmState.EmoteStyles.Length - 1);
            ImGui.Spacing();
            ImGui.TextColored(Crystal, "Descriptions des PNJ (emote RP)");
            ImGui.SetNextItemWidth(220);
            if (ImGui.BeginCombo("Signes autour du texte", GmState.EmoteStyles[gm.EmoteStyle]))
            {
                for (var i = 0; i < GmState.EmoteStyles.Length; i++)
                    if (ImGui.Selectable(GmState.EmoteStyles[i], i == gm.EmoteStyle)) gm.EmoteStyle = i;
                ImGui.EndCombo();
            }

            ImGui.TextColored(Soft, "Exemple : " + GmState.Emote("Gobelin bondit hors des fourrés.", gm.EmoteStyle));
        }

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Rôle");
        ImGui.Checkbox("Se souvenir de mon rôle et ne plus demander à l'ouverture", ref cfg.RememberRole);

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Difficulté du MJ (côté joueur)");
        ImGui.Checkbox("Lire les annonces du MJ dans le chat pour régler le jet", ref cfg.DetectGmDifficulty);
        ImGui.TextColored(Soft, "« Diff 4 », « Difficulté 4 », « Niveau 4 », et les annonces du plugin côté MJ (caractéristique, défense, dégâts).");
        ImGui.SetNextItemWidth(260);
        ImGui.InputTextWithHint("Nom du MJ", "vide : tout le monde", ref cfg.GmName, 60);

        ImGui.Spacing();
        if (ImGui.Button("Enregistrer")) cfg.Save();
        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Personnages de test");
        ImGui.BeginDisabled(this.Roller.Pending != null);
        if (ImGui.Button("Ajouter ou réinitialiser les 3 personnages de test"))
        {
            cfg.Characters.RemoveAll(ch => ch.Name.StartsWith("[Test]", StringComparison.Ordinal));
            cfg.Characters.AddRange(Samples.Create());
            cfg.Active = Math.Clamp(cfg.Active, 0, cfg.Characters.Count - 1);
            this.skillIndex = 0;
            this.checkedMods.Clear();
            cfg.Save();
        }

        ImGui.EndDisabled();
        ImGui.TextColored(Soft, "Remplace les fiches dont le nom commence par [Test] ; tes propres fiches ne sont pas touchées.");

        ImGui.TextColored(Soft, "Rang 3 par l'éther, Rang 1 en première ligne, Rang 2 à distance (Affaibli). Leur nom commence par [Test].");
        ImGui.Spacing();
        ImGui.TextColored(Soft, "Commandes : /aetherglyph ou /aeg");
    }
}
