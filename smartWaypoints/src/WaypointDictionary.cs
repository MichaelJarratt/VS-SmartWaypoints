using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using HarmonyLib;
using smartWaypoints.src;
using Vintagestory.API.Client;
using Vintagestory.GameContent;

namespace smartWaypoints;

public class WaypointDictionary
{
    protected static WaypointDictionary instance;

    private ICoreClientAPI capi;
    private Dictionary<string, WaypointMetaData> waypointConfig;
    private Boolean allowConfigSave = true;

    public static void init(ICoreClientAPI api)
    {
        api.Logger.Event("WayPointDictionary, Innit");
        instance = new WaypointDictionary(api);
    }

    public static WaypointDictionary getInstance()
    {
        //Technically not safe because it needs to be initialised first, but it's my mod and I'm the only one who's going to be using this. Sue me.
        return instance;
    }

    public WaypointDictionary(ICoreClientAPI api)
    {
        capi = api;       

        //Load config or create new if first time
        try
        {
            waypointConfig = capi.LoadModConfig<Dictionary<string, WaypointMetaData>>("smartWaypoints.json");
        }
        catch (Exception e)
        {
            allowConfigSave = false;
            capi.Logger.Event(String.Format("Unable to load mod config on account of following error: {0}", e));
            capi.Logger.Event("To protect any existing configuration this session will not allow the config to be saved.");
            capi.ShowChatMessage("ERROR: SmartwayPoints unable to load configuration. Search for \"smartWaypoints\" %APPDATA%/VintageStoryData/Logs/client-main.log for details");
        }

        if(waypointConfig == null)
        {
            waypointConfig = new();
        }
    }

    public void registerConfig(string name, string icon, string colour)
    {
        capi.Logger.Event(String.Format("WaypointDictionary registerConfig: {0} = {1}, {2}", name, icon, colour));
        waypointConfig[name] = WaypointMetaData.of(icon, colour);

        if(allowConfigSave)
        {
            //Save config
            capi.StoreModConfig(waypointConfig, "smartWaypoints.json");
        }
    }

    public (string icon, string colour) getConfigOrDefault(string name)
    {
        var wmd = instance.waypointConfig.GetValueOrDefault(name);
        string icon;
        string colour;


        if(wmd != null)
        {
            icon = wmd.icon;
            colour = wmd.colour;
            capi.Logger.Event(String.Format("WaypointDictionary getConfigOrNull: {0} = {1}, {2}", name, icon, colour));
        }
        else
        {
            icon = SmartWaypointConstants.defaultIcon;
            colour = SmartWaypointConstants.defaultColour;
            capi.Logger.Event(String.Format("WaypointDictionary getConfigOrNull - Defaulting to: {0} = {1}, {2}", name, icon, colour));
        }

        return (icon, colour);
    }
}
