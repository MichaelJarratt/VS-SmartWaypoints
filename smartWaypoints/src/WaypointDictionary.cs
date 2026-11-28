using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Vintagestory.API.Client;
using Vintagestory.GameContent;

namespace smartWaypoints;

public class WaypointDictionary
{
    protected static WaypointDictionary instance;

    private ICoreClientAPI capi;
    Dictionary<string, (string Icon, string Colour)> waypointConfig = new();

    public static void init(ICoreClientAPI api)
    {
        api.Logger.Event("WayPontDictionary, Innit");
        instance = new WaypointDictionary(api);
    }

    public WaypointDictionary(ICoreClientAPI api)
    {
        capi = api;       
    }

    public static void registerConfig(string name, string icon, string colour)
    {
        instance.capi.Logger.Event(String.Format("WaypointDictionary registerConfig: {0} = {1}, {2}", name, icon, colour));
        instance.waypointConfig[name] = (icon, colour);
    }

    public static (string icon, string colour) getConfigOrDefault(string name)
    {
        var (icon, colour) = instance.waypointConfig.GetValueOrDefault(name);

        instance.capi.Logger.Event(String.Format("WaypointDictionary getConfigOrNull: {0} = {1}, {2}", name, icon, colour));

        if(icon == null && colour == null)
        {
            icon = "circle";
            colour = "0xFFFFFF";
            instance.capi.Logger.Event(String.Format("WaypointDictionary getConfigOrNull - Defaulting to: {0} = {1}, {2}", name, icon, colour));
        }

        return (icon, colour);
    }
}
