using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.Server;

using HarmonyLib;
using System.Reflection;

namespace smartWaypoints;

public class smartWaypointsModSystem : ModSystem
{
    internal ILogger logger;
    internal ICoreClientAPI capi;
    internal ICoreServerAPI sapi;
    internal HotkeyHandler _handler;

    private Harmony harmony;

    public override void StartClientSide(ICoreClientAPI api)
    {
        _handler = new HotkeyHandler(api);
        api.Logger.Log(EnumLogType.Event, "QuickWaypoint loaded.");

        capi = api;
        logger = api.Logger;
        // capi.SendChatMessage("Loaded");

        api.Event.OnSendChatMessage += Event_OnSendChatMessage;
        api.Event.ChatMessage += Event_ChatMessage;

        WaypointDictionary.init(api);

        harmony = new Harmony(Mod.Info.ModID);
        new EditWaypoint(api, harmony);
        harmony.PatchAll();
    }

    // public override void Start(ICoreAPI api)
    // {
    //     harmony = new Harmony(Mod.Info.ModID);
    //     harmony.PatchAll();
    // }

    public override void Dispose()
    {
        harmony?.UnpatchAll(Mod.Info.ModID);
    }

    public override void StartServerSide(ICoreServerAPI api)
    {
        sapi = api;
        logger = api.Logger;
        sapi.Event.PlayerChat += Event_PlayerChat;
    }

    //OnSendChatMessage(Client) -> ChatMessage(Server) -> PlayerChat(Client)

    private void Event_PlayerChat(IServerPlayer byPlayer, int channelId, ref string message, ref string data, BoolRef consumed)
    {
        // capi.SendChatMessage("PlayerChat");
        logger.Log(EnumLogType.Chat, "PlayerChat.");
    }


    private void Event_OnSendChatMessage(int groupId, ref string message, ref EnumHandling handled)
    {
        // capi.SendChatMessage("OnsendChatMessage");
        logger.Log(EnumLogType.Chat, "OnSendChatMessage.");
    }

    private void Event_ChatMessage(int groupId, string message, EnumChatType chattype, string data)
    {
        // capi.SendChatMessage("ChatMessage");
        logger.Log(EnumLogType.Chat, "ChatMessage.");
    }


    // public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Client;
    public override bool ShouldLoad(EnumAppSide forSide) => true;
}
