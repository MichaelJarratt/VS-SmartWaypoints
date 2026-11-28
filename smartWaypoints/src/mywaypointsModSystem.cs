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
    internal HotkeyHandler handler;

    private Harmony harmony;

    public override void StartClientSide(ICoreClientAPI api)
    {
        capi = api;
        logger = api.Logger;

        //Init
        logger.Log(EnumLogType.Event, "SmartWaypoints Loading.");
        handler = new HotkeyHandler(capi);
        WaypointDictionary.init(capi);

        //Apply Harmony patches
        harmony = new Harmony(Mod.Info.ModID);
        new EditWaypoint(api);
        harmony.PatchAll();
        
        logger.Log(EnumLogType.Event, "SmartWaypoint Loaded.");
    }

    public override void Dispose()
    {
        harmony?.UnpatchAll(Mod.Info.ModID);
    }

    public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Client;
}
