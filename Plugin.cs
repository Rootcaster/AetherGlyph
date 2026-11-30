using System;
using Dalamud.Game.Chat;
using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace AetherGlyph;

public sealed class Plugin : IDalamudPlugin
{
    private const string Command = "/aetherglyph";
    private const string CommandShort = "/aeg";

    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IChatGui ChatGui { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static IPlayerState PlayerState { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;

    private readonly WindowSystem windows = new("AetherGlyph");
    private readonly MainWindow mainWindow;

    public Configuration Config { get; }
    public Roller Roller { get; }

    public Plugin()
    {
        this.Config = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        if (this.Config.Characters.Count == 0) this.Config.Characters.AddRange(Samples.Create());
        var repaired = false;
        foreach (var c in this.Config.Characters)
        {
            repaired |= c.RemoveDuplicates();
            c.Clamp();
        }

        if (repaired) this.Config.Save();
        this.Config.Gm ??= new GmState();
        this.Config.Gm.Party ??= [];
        this.Config.Gm.Party.RemoveAll(x => x?.Sheet == null);
        foreach (var x in this.Config.Gm.Party) x.Sheet.Clamp();
        this.Roller = new Roller(this.Config);

        this.mainWindow = new MainWindow(this);
        this.windows.AddWindow(this.mainWindow);

        var info = new CommandInfo(this.OnCommand) { HelpMessage = "Ouvre la fiche de personnage et les jets d'AetherGlyph." };
        CommandManager.AddHandler(Command, info);
        CommandManager.AddHandler(CommandShort, info);

        PluginInterface.UiBuilder.Draw += this.windows.Draw;
        PluginInterface.UiBuilder.OpenMainUi += this.mainWindow.Toggle;
        PluginInterface.UiBuilder.OpenConfigUi += this.mainWindow.Toggle;
        Framework.Update += this.OnUpdate;
        ChatGui.ChatMessage += this.OnChat;
    }

    public void Dispose()
    {
        ChatGui.ChatMessage -= this.OnChat;
        Framework.Update -= this.OnUpdate;
        PluginInterface.UiBuilder.Draw -= this.windows.Draw;
        PluginInterface.UiBuilder.OpenMainUi -= this.mainWindow.Toggle;
        PluginInterface.UiBuilder.OpenConfigUi -= this.mainWindow.Toggle;
        CommandManager.RemoveHandler(Command);
        CommandManager.RemoveHandler(CommandShort);
        this.windows.RemoveAllWindows();
        this.Config.Save();
    }

    private void OnCommand(string command, string args) => this.mainWindow.Toggle();

    private void OnUpdate(IFramework framework) => this.Roller.Update();

    private void OnChat(IHandleableChatMessage message) => this.Roller.OnChat(message);
}
