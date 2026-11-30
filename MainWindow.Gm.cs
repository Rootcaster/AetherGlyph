using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace AetherGlyph;

/// <summary>Écran de choix du rôle, onglets du MJ et rappel des règles.</summary>
public sealed partial class MainWindow
{
    private bool roleChosen;

    private GmState Gm => this.Config.Gm;

    // ---------------------------------------------------------------- choix du rôle

    private void DrawRoleChooser()
    {
        var cfg = this.Config;
        ImGui.Spacing();
        ImGui.TextColored(Gold, "AetherGlyph");
        ImGui.TextColored(Soft, "Tu ouvres le plugin en tant que :");
        ImGui.Spacing();

        var width = (ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2f;
        var size = new Vector2(width, 90);
        if (ImGui.Button("Joueur\nFiche de personnage et jets", size))
        {
            cfg.Role = 0;
            this.roleChosen = true;
            cfg.Save();
        }

        ImGui.SameLine();
        if (ImGui.Button("Maître du jeu\nScène, PNJ, notes, règles", size))
        {
            cfg.Role = 1;
            this.roleChosen = true;
            cfg.Save();
        }

        ImGui.Spacing();
        ImGui.Checkbox("Se souvenir de mon choix et ne plus demander à l'ouverture", ref cfg.RememberRole);
        ImGui.TextColored(Soft, "Le bouton « Changer de rôle », en haut de la fenêtre, reste toujours disponible.");
        ImGui.Spacing();
        ImGui.Separator();
        ImGui.PushStyleColor(ImGuiCol.Text, Soft);
        ImGui.TextWrapped("Tout se passe sur ton ordinateur : aucun compte, aucun serveur, rien n'est stocké ailleurs. "
            + "Le joueur et le MJ s'échangent simplement un code de fiche, puis tout passe par le chat du jeu.");
        ImGui.Spacing();
        ImGui.TextWrapped("AetherGlyph, jeu de rôle pour FF14 adapté du Cypher System. Plugin par RootCaster.");
        ImGui.PopStyleColor();
    }

    private void DrawRoleBar()
    {
        ImGui.TextColored(Gold, this.Config.Role == 1 ? "Maître du jeu" : "Joueur");
        ImGui.SameLine();
        if (ImGui.SmallButton("Changer de rôle")) this.roleChosen = false;
        var queued = this.Roller.QueuedMessages;
        if (queued > 0)
        {
            ImGui.SameLine();
            ImGui.TextColored(Soft, $"· {queued} message(s) à envoyer, prochain dans {this.Roller.NextSendIn:0.0} s");
            ImGui.SameLine();
            if (ImGui.SmallButton("Arrêter l'envoi")) this.Roller.ClearQueue();
        }
    }

    private static void Tab(string label, Action draw)
    {
        if (!ImGui.BeginTabItem(label)) return;
        ImGui.BeginChild("##" + label);
        draw();
        ImGui.EndChild();
        ImGui.EndTabItem();
    }

    private void DrawGm()
    {
        if (!ImGui.BeginTabBar("##gmtabs")) return;
        Tab("Scène", this.DrawSceneTab);
        Tab("Combat", this.DrawNpcTab);
        Tab("Joueurs", this.DrawPartyTab);
        Tab("Notes", this.DrawNotesTab);
        Tab("Règles", this.DrawRulesTab);
        Tab("Réglages", this.DrawSettingsTab);
        ImGui.EndTabBar();
    }

    // ---------------------------------------------------------------- onglet Scène

    private void DrawSceneTab()
    {
        var gm = this.Gm;
        ImGui.TextColored(Crystal, "Description de la scène");
        ImGui.InputTextMultiline("##scene", ref gm.SceneText, 4000, new Vector2(-1, 150));
        var chunks = Roller.SplitForChat(gm.SceneText).Count;
        ImGui.TextColored(Soft, chunks == 0 ? "Vide : seul le jet sera annoncé." : $"Sera envoyée en {chunks} message(s). Une ligne vide ou un retour à la ligne commence un nouveau message.");

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Jet demandé aux joueurs");
        ImGui.SetNextItemWidth(-1);
        ImGui.SliderInt("##scenediff", ref gm.SceneDifficulty, 0, 10, $"Difficulté %d  (seuil {gm.SceneDifficulty * 3})");
        gm.SceneDifficulty = Math.Clamp(gm.SceneDifficulty, 0, 10);
        ImGui.TextColored(Soft, "Caractéristique visée");
        for (var i = 0; i < 4; i++)
        {
            if (i > 0) ImGui.SameLine();
            ImGui.RadioButton(i < 3 ? Rules.PoolNames[i] : "Au choix du joueur", ref gm.ScenePool, i);
        }

        var line = GmState.RollLine(gm.ScenePool, gm.SceneDifficulty);
        ImGui.TextColored(Gold, line);
        ImGui.TextColored(Soft, "Les joueurs qui ont le plugin voient leur jet se régler tout seul sur cette annonce.");

        ImGui.Spacing();
        ImGui.TextColored(Crystal, "Canal");
        this.DrawChannelPicker();

        var hasText = chunks > 0;
        var half = (ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2f;
        ImGui.BeginDisabled(!hasText);
        if (ImGui.Button("Envoyer la description, puis le jet", new Vector2(-1, 34)))
        {
            var text = gm.SceneText;
            this.SendOrConfirm(Preview(text) + "\n" + line, () =>
            {
                this.Roller.SayLong(text);
                this.Roller.Say(line);
            });
        }

        if (ImGui.Button("Description seule", new Vector2(half, 0)))
        {
            var text = gm.SceneText;
            this.SendOrConfirm(Preview(text), () => this.Roller.SayLong(text));
        }

        ImGui.EndDisabled();
        ImGui.SameLine();
        if (ImGui.Button("Jet seul", new Vector2(half, 0)))
            this.SendOrConfirm(line, () => this.Roller.Say(line));

        ImGui.Spacing();
        if (ImGui.SmallButton("Vider la description")) gm.SceneText = "";

        ImGui.Spacing();
        ImGui.Separator();
        ImGui.TextColored(Soft, "Repères : 1 échelle sous la pluie · 2 traces fraîches · 3 serrure ordinaire · 4 garde méfiant · 5 paroi de glace · 6 terminal allagois · 7 et plus : à baisser avant de lancer.");
    }

    private static string Preview(string text)
    {
        text = text.Replace('\r', ' ').Replace('\n', ' ').Trim();
        return text.Length <= 220 ? text : text[..220] + "…";
    }

    // ---------------------------------------------------------------- onglet PNJ

    private Vector2 windowSize;
    private bool npcTabWidened;

    private void DrawNpcTab()
    {
        var gm = this.Gm;

        // Deux colonnes ne tiennent pas dans la fenêtre étroite d'origine : on l'élargit une fois, le MJ reste libre de la réduire ensuite.
        if (!this.npcTabWidened)
        {
            this.npcTabWidened = true;
            if (this.windowSize.X < 860) ImGui.SetWindowSize(this.WindowName, new Vector2(900, this.windowSize.Y));
        }

        // Bandeau commun aux deux colonnes : tour, groupe, canal.
        ImGui.TextColored(Crystal, $"Tour {gm.Round}");
        ImGui.SameLine();
        if (ImGui.SmallButton("Tour suivant")) gm.Round++;
        ImGui.SameLine();
        if (ImGui.SmallButton("Nouveau combat"))
        {
            gm.Round = 1;
            gm.InitCurrent = 0;
            foreach (var n in gm.Npcs)
                foreach (var pw in n.Powers) pw.Used = false;
        }

        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Revient au tour 1, rend leurs pouvoirs à tous les PNJ\net redonne la main au premier de l'ordre d'initiative.\nLes PV ne sont pas touchés.");
        ImGui.SameLine();
        ImGui.SetNextItemWidth(90);
        ImGui.InputInt("Joueurs", ref gm.Players);
        gm.Players = Math.Clamp(gm.Players, 1, 8);
        ImGui.SameLine();
        ImGui.SetNextItemWidth(110);
        ImGui.SliderInt("Transcendance", ref gm.Transcendence, 0, 3);
        Help("Jauge de groupe : +1 à chaque 19 ou 20 des joueurs et à chaque intrusion acceptée.\nÀ 3, un joueur peut la déclencher, puis elle retombe à 0.");

        ImGui.TextColored(Crystal, "Canal des annonces");
        ImGui.SameLine();
        this.DrawChannelPicker();
        ImGui.Separator();

        // Deux colonnes : les PNJ à gauche, l'initiative à droite.
        var spacing = ImGui.GetStyle().ItemSpacing.X;
        var total = ImGui.GetContentRegionAvail().X;
        var right = Math.Clamp(total * 0.38f, 250f, 380f);
        var left = Math.Max(200f, total - right - spacing);

        ImGui.BeginChild("##npccol", new Vector2(left, 0));
        this.DrawNpcColumn();
        ImGui.EndChild();
        ImGui.SameLine();
        ImGui.BeginChild("##initcol", new Vector2(0, 0), true);
        this.DrawInitiative();
        ImGui.EndChild();
    }

    private void DrawNpcColumn()
    {
        var gm = this.Gm;
        ImGui.TextColored(Gold, "PNJ");
        ImGui.SetNextItemWidth(90);
        ImGui.InputInt("Niveau", ref gm.NewLevel);
        gm.NewLevel = Math.Clamp(gm.NewLevel, 1, 10);
        ImGui.SameLine();
        if (ImGui.Button("+ Ennemi")) this.AddNpc(false);
        ImGui.SameLine();
        if (ImGui.Button("+ Boss")) this.AddNpc(true);
        Help("Ennemi : seuil Niveau × 3, Niveau dégâts, Niveau × 3 PV.\nBoss : PV = Niveau × 2 × joueurs, dégâts = Niveau + 2.");
        ImGui.Separator();

        if (gm.Npcs.Count == 0)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, Soft);
            ImGui.TextWrapped("Aucun PNJ. Choisis un Niveau puis « + Ennemi » ou « + Boss ».");
            ImGui.PopStyleColor();
            return;
        }

        var remove = -1;
        var duplicate = -1;
        for (var i = 0; i < gm.Npcs.Count; i++)
        {
            var n = gm.Npcs[i];
            n.Clamp();
            ImGui.PushID(1000 + i);
            var down = n.Hp <= 0;
            var title = $"{n.Name}  ·  Niv {n.Level}  ·  PV {n.Hp}/{n.HpMax}{(n.Boss ? "  ·  boss" : "")}{(down ? "  ·  vaincu" : "")}###npc";
            if (down) ImGui.PushStyleColor(ImGuiCol.Text, Soft);
            var open = ImGui.CollapsingHeader(title, ImGuiTreeNodeFlags.DefaultOpen);
            if (down) ImGui.PopStyleColor();
            if (open) this.DrawNpc(n, ref remove, ref duplicate, i);
            ImGui.PopID();
        }

        if (duplicate >= 0)
        {
            var src = gm.Npcs[duplicate];
            gm.Npcs.Insert(duplicate + 1, src.Copy(src.Name.Trim() + " (bis)"));
        }

        if (remove >= 0) gm.Npcs.RemoveAt(remove);
    }

    private void DrawInitiative()
    {
        var gm = this.Gm;
        gm.InitPlayers ??= [];
        ImGui.PushID("init");
        ImGui.TextColored(Gold, "Initiative");
        ImGui.PushStyleColor(ImGuiCol.Text, Soft);
        ImGui.TextWrapped("Coche les joueurs qui ont réussi leur jet d'initiative : ils agissent avant les PNJ, les autres après.");
        ImGui.PopStyleColor();

        if (ImGui.SmallButton("+ Joueur")) gm.InitPlayers.Add(new InitPlayer());
        ImGui.SameLine();
        ImGui.BeginDisabled(gm.Party.Count == 0);
        if (ImGui.SmallButton("+ Fiches importées"))
        {
            foreach (var pl in gm.Party)
            {
                var name = pl.Sheet.Name.Trim().Length > 0 ? pl.Sheet.Name.Trim() : pl.Owner.Trim();
                if (name.Length > 0 && !gm.InitPlayers.Exists(p => string.Equals(p.Name.Trim(), name, StringComparison.OrdinalIgnoreCase)))
                    gm.InitPlayers.Add(new InitPlayer { Name = name });
            }
        }

        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled)) ImGui.SetTooltip("Ajoute les personnages de l'onglet Joueurs qui ne sont pas encore dans la liste.");
        ImGui.SameLine();
        if (ImGui.SmallButton("Tout décocher"))
            foreach (var p in gm.InitPlayers) p.Before = false;

        var removePlayer = -1;
        for (var i = 0; i < gm.InitPlayers.Count; i++)
        {
            var p = gm.InitPlayers[i];
            ImGui.PushID(i);
            ImGui.Checkbox("##b", ref p.Before);
            if (ImGui.IsItemHovered()) ImGui.SetTooltip("Coché : agit avant les PNJ.");
            ImGui.SameLine();
            ImGui.SetNextItemWidth(Math.Max(80, ImGui.GetContentRegionAvail().X - 30));
            ImGui.InputTextWithHint("##n", "Nom du joueur", ref p.Name, 60);
            ImGui.SameLine();
            if (ImGui.SmallButton("x")) removePlayer = i;
            ImGui.PopID();
        }

        if (removePlayer >= 0) gm.InitPlayers.RemoveAt(removePlayer);

        var order = gm.InitiativeOrder();
        if (order.Count == 0)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, Soft);
            ImGui.TextWrapped("Personne dans l'ordre pour l'instant : ajoute des joueurs ou des PNJ.");
            ImGui.PopStyleColor();
        }
        else
        {
            gm.InitCurrent = Math.Clamp(gm.InitCurrent, 0, order.Count - 1);
            ImGui.Separator();
            ImGui.TextColored(Crystal, $"Ordre du tour {gm.Round}");
            Help("Celui qui agit est en surbrillance. Clique sur un nom pour lui donner la main.\nLes PNJ vaincus sortent de l'ordre.");
            for (var i = 0; i < order.Count; i++)
            {
                var e = order[i];
                var acting = i == gm.InitCurrent;
                ImGui.PushStyleColor(ImGuiCol.Text, acting ? Gold : e.IsNpc ? Soft : Crystal);
                if (ImGui.Selectable($"{(acting ? ">>" : "   ")} {e.Name}{(e.IsNpc ? "  (PNJ)" : "")}{(acting ? "  ·  agit" : "")}##o{i}", acting))
                    gm.InitCurrent = i;
                ImGui.PopStyleColor();
            }

            if (ImGui.Button("< Précédent")) gm.InitiativeStep(-1);
            ImGui.SameLine();
            if (ImGui.Button("Suivant >")) gm.InitiativeStep(1);
            if (ImGui.IsItemHovered()) ImGui.SetTooltip("Après le dernier, on repart du premier et le tour avance de 1.");
            if (ImGui.Button("Annoncer qui agit", new Vector2(-1, 0)))
            {
                var acting = gm.ActingLine();
                this.SendOrConfirm(acting, () => this.Roller.Say(acting));
            }

            if (ImGui.Button("Rappeler l'ordre d'initiative", new Vector2(-1, 0)))
            {
                var line = gm.InitiativeLine();
                this.SendOrConfirm(line, () => this.Roller.SayLong(line));
            }
        }

        ImGui.PopID();
        ImGui.Spacing();
    }

    /// <summary>Envoie la description du PNJ s'il y en a une, puis l'annonce de son attaque.</summary>
    private void AnnounceAttack(Npc n, bool zone)
    {
        var line = n.AttackLine(zone);
        var text = n.DescriptionText(this.Gm.EmoteStyle);
        if (text.Length == 0)
        {
            this.SendOrConfirm(line, () => this.Roller.Say(line));
            return;
        }

        this.SendOrConfirm(Preview(text) + "\n" + line, () =>
        {
            this.Roller.SayLong(text);
            this.Roller.Say(line);
        });
    }

    private void AddNpc(bool boss)
    {
        var gm = this.Gm;
        var npc = new Npc { Name = boss ? "Boss" : $"Ennemi {gm.Npcs.Count + 1}", Level = gm.NewLevel, Boss = boss };
        npc.ApplyLevel(gm.Players);
        if (boss) npc.Powers.Add(new NpcPower { Name = "Attaque de zone", Desc = "Chaque tour, en plus de son attaque : tous les joueurs doivent se défendre." });
        gm.Npcs.Add(npc);
    }

    private void DrawNpc(Npc n, ref int remove, ref int duplicate, int index)
    {
        var gm = this.Gm;
        ImGui.SetNextItemWidth(220);
        ImGui.InputText("Nom", ref n.Name, 60);
        ImGui.SameLine();
        ImGui.Checkbox("Boss", ref n.Boss);

        ImGui.PushStyleColor(ImGuiCol.PlotHistogram, PoolColors[0]);
        ImGui.ProgressBar((float)n.Hp / Math.Max(1, n.HpMax), new Vector2(-1, 0), $"PV {n.Hp} / {n.HpMax}");
        ImGui.PopStyleColor();

        if (ImGui.BeginTable("##stats", 5, ImGuiTableFlags.SizingFixedFit))
        {
            ImGui.TableSetupColumn("Niveau");
            ImGui.TableSetupColumn("PV");
            ImGui.TableSetupColumn("PV max");
            ImGui.TableSetupColumn("Dégâts");
            ImGui.TableSetupColumn("Armure");
            ImGui.TableHeadersRow();
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            ImGui.SetNextItemWidth(60);
            ImGui.InputInt("##lvl", ref n.Level, 0);
            ImGui.TableNextColumn();
            ImGui.SetNextItemWidth(60);
            ImGui.InputInt("##hp", ref n.Hp, 0);
            ImGui.TableNextColumn();
            ImGui.SetNextItemWidth(60);
            ImGui.InputInt("##hpmax", ref n.HpMax, 0);
            ImGui.TableNextColumn();
            ImGui.SetNextItemWidth(60);
            ImGui.InputInt("##dmg", ref n.Damage, 0);
            ImGui.TableNextColumn();
            ImGui.SetNextItemWidth(60);
            ImGui.InputInt("##arm", ref n.Armor, 0);
            ImGui.EndTable();
        }

        ImGui.TextColored(Soft, $"Seuil pour le toucher ou s'en défendre : {n.Threshold}");
        ImGui.SameLine();
        if (ImGui.SmallButton("Recalculer depuis le Niveau")) n.ApplyLevel(gm.Players);
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Remet les PV au maximum et les dégâts aux valeurs du livre pour ce Niveau.");

        // Dégâts reçus par le PNJ
        ImGui.SetNextItemWidth(90);
        ImGui.InputInt("##in", ref n.DamageInput);
        ImGui.SameLine();
        ImGui.Checkbox("Armure ignorée", ref n.IgnoreArmor);
        var taken = Math.Max(0, n.DamageInput - (n.IgnoreArmor ? 0 : n.Armor));
        ImGui.SameLine();
        if (ImGui.Button($"Infliger {taken}")) n.Hp = Math.Max(0, n.Hp - taken);
        ImGui.SameLine();
        if (ImGui.Button($"Soigner {n.DamageInput}")) n.Hp = Math.Min(n.HpMax, n.Hp + n.DamageInput);

        // Annonces
        ImGui.TextColored(Crystal, "Cible de l'attaque");
        ImGui.SameLine();
        ImGui.SetNextItemWidth(200);
        if (ImGui.BeginCombo("##targetpick", n.Target.Trim().Length > 0 ? n.Target.Trim() : "Personne en particulier"))
        {
            if (ImGui.Selectable("Personne en particulier", n.Target.Trim().Length == 0)) n.Target = "";
            var names = gm.PlayerNames();
            foreach (var name in names)
                if (ImGui.Selectable(name, string.Equals(name, n.Target.Trim(), StringComparison.OrdinalIgnoreCase))) n.Target = name;
            if (names.Count == 0) ImGui.TextDisabled("Aucun joueur : ajoute-les dans l'initiative\nou importe leurs fiches.");
            ImGui.EndCombo();
        }

        ImGui.SameLine();
        ImGui.SetNextItemWidth(Math.Max(100, ImGui.GetContentRegionAvail().X));
        ImGui.InputTextWithHint("##target", "ou un nom libre", ref n.Target, 60);
        n.AttackText ??= "";
        ImGui.InputTextMultiline("##atktext", ref n.AttackText, 1000, new Vector2(-1, 48));
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Description facultative : ce que fait le PNJ, comment il frappe…\nElle est envoyée juste avant l'annonce de l'attaque.\nÉcris {cible} pour y mettre le nom de la cible choisie au-dessus.");
        if (ImGui.SmallButton("+ {cible}"))
            n.AttackText = n.AttackText.Length == 0 || n.AttackText.EndsWith(' ') || n.AttackText.EndsWith('\n') ? n.AttackText + Npc.TargetTag : n.AttackText + " " + Npc.TargetTag;
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Ajoute la balise {cible} à la fin du texte.\nElle est remplacée par la cible de l'attaque, ou par « sa cible » si personne n'est choisi.");
        ImGui.SameLine();
        var hasText = n.AttackText.Trim().Length > 0;
        if (!hasText) ImGui.TextColored(Soft, "Description facultative, envoyée avant l'attaque.");
        else
        {
            ImGui.NewLine();
            ImGui.PushStyleColor(ImGuiCol.Text, Gold);
            ImGui.TextWrapped(n.DescriptionText(gm.EmoteStyle));
            ImGui.PopStyleColor();
            if (ImGui.SmallButton("Envoyer la description seule"))
            {
                var text = n.DescriptionText(this.Gm.EmoteStyle);
                this.SendOrConfirm(Preview(text), () => this.Roller.SayLong(text));
            }

            ImGui.SameLine();
            if (ImGui.SmallButton("Vider")) n.AttackText = "";
        }

        if (ImGui.Button("Annoncer son attaque")) this.AnnounceAttack(n, false);
        ImGui.SameLine();
        if (ImGui.Button("Attaque de zone")) this.AnnounceAttack(n, true);

        ImGui.SameLine();
        if (ImGui.Button("Annoncer son Niveau"))
        {
            var line = n.TargetLine();
            this.SendOrConfirm(line, () => this.Roller.Say(line));
        }

        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Donne aux joueurs le Niveau et le seuil pour l'attaquer.\nSes PV et son Armure ne sont jamais envoyés.");

        // Pouvoirs spéciaux
        ImGui.TextColored(Crystal, "Pouvoirs spéciaux");
        var removePower = -1;
        for (var k = 0; k < n.Powers.Count; k++)
        {
            var pw = n.Powers[k];
            ImGui.PushID(k);
            ImGui.Checkbox("##used", ref pw.Used);
            if (ImGui.IsItemHovered()) ImGui.SetTooltip("Coché : pouvoir déjà utilisé.");
            ImGui.SameLine();
            ImGui.SetNextItemWidth(150);
            ImGui.InputTextWithHint("##pn", "Nom", ref pw.Name, 60);
            ImGui.SameLine();
            ImGui.SetNextItemWidth(Math.Max(120, ImGui.GetContentRegionAvail().X - 120));
            ImGui.InputTextWithHint("##pd", "Effet", ref pw.Desc, 300);
            ImGui.SameLine();
            if (ImGui.SmallButton("Annoncer"))
            {
                var desc = pw.Desc.Trim();
                var line = $"{n.Name.Trim()} utilise {pw.Name.Trim()}{(desc.Length > 0 ? " : " + desc : " !")}";
                var power = pw;
                this.SendOrConfirm(line, () =>
                {
                    this.Roller.SayLong(line);
                    power.Used = true;
                });
            }

            ImGui.SameLine();
            if (ImGui.SmallButton("x")) removePower = k;
            ImGui.PopID();
        }

        if (removePower >= 0) n.Powers.RemoveAt(removePower);
        if (ImGui.SmallButton("+ Pouvoir")) n.Powers.Add(new NpcPower());

        ImGui.InputTextMultiline("##npcnotes", ref n.Notes, 1000, new Vector2(-1, 44));
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Notes sur ce PNJ : tactique, faiblesse, butin…");

        if (ImGui.SmallButton("Dupliquer")) duplicate = index;
        ImGui.SameLine();
        ImGui.BeginDisabled(!ImGui.GetIO().KeyCtrl);
        if (ImGui.SmallButton("Supprimer")) remove = index;
        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled)) ImGui.SetTooltip("Maintiens Ctrl pour supprimer ce PNJ.");
        ImGui.Spacing();
    }

    // ---------------------------------------------------------------- onglet Joueurs

    private string importMessage = "";
    private bool importOk;

    private void DrawPartyTab()
    {
        var party = this.Gm.Party;
        if (ImGui.Button("Importer une fiche depuis le presse-papiers"))
        {
            this.importOk = ShareCode.TryDecode(ImGui.GetClipboardText(), out var player, out var error);
            this.importMessage = this.importOk ? ShareCode.Store(party, player) : error;
            if (this.importOk) this.Config.Save();
        }

        Help("Le joueur clique « Copier le code de ma fiche » dans son onglet Fiche et te l'envoie en message privé.\nCopie son message, puis clique ici. Réimporter remplace sa fiche.");
        if (this.importMessage.Length > 0)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, this.importOk ? Green : Red);
            ImGui.TextWrapped(this.importMessage);
            ImGui.PopStyleColor();
        }

        ImGui.PushStyleColor(ImGuiCol.Text, Soft);
        ImGui.TextWrapped("Les Réserves se mettent à jour toutes seules quand le joueur lance un jet ou clique « Annoncer mes Réserves au MJ », dans un canal que tu vois.");
        ImGui.PopStyleColor();
        ImGui.Separator();

        if (party.Count == 0)
        {
            ImGui.TextColored(Soft, "Aucune fiche de joueur importée.");
            return;
        }

        var remove = -1;
        for (var i = 0; i < party.Count; i++)
        {
            var pl = party[i];
            var c = pl.Sheet;
            ImGui.PushID(3000 + i);
            var state = c.EmptyPools();
            var title = $"{pl.Owner}  ·  {c.Name}  ·  {c.StateLabel}  ·  P {c.Cur[0]}  C {c.Cur[1]}  É {c.Cur[2]}###pl";
            if (state >= 2) ImGui.PushStyleColor(ImGuiCol.Text, Red);
            else if (state == 1) ImGui.PushStyleColor(ImGuiCol.Text, Gold);
            var open = ImGui.CollapsingHeader(title, ImGuiTreeNodeFlags.DefaultOpen);
            if (state >= 1) ImGui.PopStyleColor();
            if (open && this.DrawPlayerSheet(pl)) remove = i;
            ImGui.PopID();
        }

        if (remove >= 0)
        {
            party.RemoveAt(remove);
            this.Config.Save();
        }
    }

    /// <summary>Affiche la fiche d'un joueur. Renvoie vrai si le MJ demande à la retirer.</summary>
    private bool DrawPlayerSheet(PlayerSheet pl)
    {
        var c = pl.Sheet;
        ImGui.TextColored(Soft, $"{c.Type} {c.Descriptor} qui {c.Concept} · {c.Poste} · Rang {c.Rank} · Effort {c.Effort} · Armure {c.Armor} · {c.Weapon} ({c.WeaponDamage} dégâts)");

        for (var i = 0; i < 3; i++)
        {
            ImGui.PushID(i);
            if (ImGui.Button("-", new Vector2(26, 0))) c.Cur[i] = Math.Max(0, c.Cur[i] - 1);
            ImGui.SameLine();
            if (ImGui.Button("+", new Vector2(26, 0))) c.Cur[i] = Math.Min(c.Max[i], c.Cur[i] + 1);
            ImGui.SameLine();
            var frac = c.Max[i] > 0 ? (float)c.Cur[i] / c.Max[i] : 0f;
            ImGui.PushStyleColor(ImGuiCol.PlotHistogram, PoolColors[i]);
            ImGui.ProgressBar(frac, new Vector2(-1, 0), $"{Rules.PoolNames[i]}  {c.Cur[i]} / {c.Max[i]}   (Maîtrise {c.Edge[i]})");
            ImGui.PopStyleColor();
            ImGui.PopID();
        }

        if (pl.LastLine.Length > 0)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, Crystal);
            ImGui.TextWrapped($"{pl.LastUpdate:HH:mm} · {pl.LastLine}");
            ImGui.PopStyleColor();
        }
        else
        {
            ImGui.TextColored(Soft, $"Importée à {pl.Imported:HH:mm}, aucun jet lu depuis.");
        }

        if (ImGui.TreeNode("Détail de la fiche"))
        {
            ImGui.PushTextWrapPos(0);
            var skills = new System.Collections.Generic.List<string>();
            foreach (var s in c.Skills)
                if (s.Name.Trim().Length > 0) skills.Add($"{s.Name.Trim()} ({(s.Level >= 2 ? "S" : "E")})");
            ImGui.TextUnformatted($"Compétences : {(skills.Count > 0 ? string.Join(", ", skills) : "aucune")}");
            ImGui.TextUnformatted($"Point faible : {c.Weakness}");
            var mods = new System.Collections.Generic.List<string>();
            foreach (var m in c.Modifiers)
                if (m.Name.Trim().Length > 0) mods.Add($"{m.Name.Trim()} ({m.Summary()})");
            if (mods.Count > 0) ImGui.TextUnformatted($"Facilités : {string.Join(" ; ", mods)}");
            if (c.TypeAbilities.Trim().Length > 0) ImGui.TextUnformatted($"Aptitudes de Voie :\n{c.TypeAbilities.Trim()}");
            if (c.PosteAbilities.Trim().Length > 0) ImGui.TextUnformatted($"Techniques :\n{c.PosteAbilities.Trim()}");
            ImGui.TextUnformatted($"Vocation d'origine : {(c.VocationOrigin.Trim().Length > 0 ? c.VocationOrigin.Trim() : "non précisée")}\nSignature : {c.TraitCatalog} ({c.TraitName})");
            ImGui.TextUnformatted($"Grand pouvoir : {c.PowerCatalog} ({c.PowerName}){(c.PowerUsed ? ", utilisé" : "")}");
            var eclats = string.Join(", ", new[] { c.Eclat1, c.Eclat2 }.AsEnumerableNonEmpty());
            ImGui.TextUnformatted($"Éclats : {(eclats.Length > 0 ? eclats : "aucun")}");
            ImGui.TextUnformatted($"XP : {c.Xp} · {c.Peuple}");
            ImGui.PopTextWrapPos();
            ImGui.TreePop();
        }

        ImGui.BeginDisabled(!ImGui.GetIO().KeyCtrl);
        var remove = ImGui.SmallButton("Retirer ce joueur");
        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled)) ImGui.SetTooltip("Maintiens Ctrl pour retirer cette fiche.");
        ImGui.Spacing();
        return remove;
    }

    // ---------------------------------------------------------------- onglet Notes

    private void DrawNotesTab()
    {
        var gm = this.Gm;
        if (gm.Notes.Count == 0) gm.Notes.Add(new GmNote { Title = "Séance" });
        gm.ActiveNote = Math.Clamp(gm.ActiveNote, 0, gm.Notes.Count - 1);
        var note = gm.Notes[gm.ActiveNote];

        ImGui.SetNextItemWidth(240);
        if (ImGui.BeginCombo("##notes", note.Title))
        {
            for (var i = 0; i < gm.Notes.Count; i++)
                if (ImGui.Selectable($"{gm.Notes[i].Title}##n{i}", i == gm.ActiveNote)) gm.ActiveNote = i;
            ImGui.EndCombo();
        }

        ImGui.SameLine();
        if (ImGui.Button("Nouvelle note"))
        {
            gm.Notes.Add(new GmNote());
            gm.ActiveNote = gm.Notes.Count - 1;
        }

        ImGui.SameLine();
        ImGui.BeginDisabled(gm.Notes.Count <= 1 || !ImGui.GetIO().KeyCtrl);
        if (ImGui.Button("Supprimer"))
        {
            gm.Notes.RemoveAt(gm.ActiveNote);
            gm.ActiveNote = 0;
        }

        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled)) ImGui.SetTooltip("Maintiens Ctrl pour supprimer cette note.");

        note = gm.Notes[Math.Clamp(gm.ActiveNote, 0, gm.Notes.Count - 1)];
        ImGui.SetNextItemWidth(-1);
        ImGui.InputTextWithHint("##title", "Titre", ref note.Title, 80);
        var height = Math.Max(120, ImGui.GetContentRegionAvail().Y - 34);
        ImGui.InputTextMultiline("##body", ref note.Body, 16000, new Vector2(-1, height));
        if (ImGui.Button("Enregistrer")) this.Config.Save();
        ImGui.SameLine();
        ImGui.TextColored(Soft, "Les notes restent sur ton ordinateur, rien n'est envoyé dans le chat.");
    }

    // ---------------------------------------------------------------- onglet Règles

    private void DrawRulesTab()
    {
        var isGm = this.Config.Role == 1;
        if (isGm)
        {
            ImGui.TextColored(Soft, "« Rappeler aux joueurs » envoie le résumé de la règle dans le canal choisi.");
            this.DrawChannelPicker();
            ImGui.Spacing();
        }

        for (var i = 0; i < RulesText.Sections.Length; i++)
        {
            var s = RulesText.Sections[i];
            if (s.GmOnly && !isGm) continue;
            if (!ImGui.CollapsingHeader($"{s.Title}##rule{i}")) continue;
            foreach (var line in s.Lines)
            {
                ImGui.Bullet();
                ImGui.SameLine();
                ImGui.TextWrapped(line);
            }

            if (isGm && s.Chat.Length > 0)
            {
                ImGui.PushID(2000 + i);
                if (ImGui.Button("Rappeler aux joueurs"))
                {
                    var chat = s.Chat;
                    this.SendOrConfirm(string.Join("\n", chat), () =>
                    {
                        foreach (var l in chat) this.Roller.SayLong(l);
                    });
                }

                ImGui.PopID();
            }

            ImGui.Spacing();
        }
    }
}
