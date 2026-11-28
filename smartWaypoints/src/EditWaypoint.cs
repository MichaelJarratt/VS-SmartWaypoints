using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Vintagestory.API.Client;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace smartWaypoints;

public class EditWaypoint
{
    private ICoreClientAPI capi;

    private static EditWaypoint instance;
    
    public EditWaypoint(ICoreClientAPI api)
    {
        this.capi = api;

        instance = this;
    }

    public static void handleSave(string name, string icon, string colour)
    {
        instance.innerHandleSave(name, icon, colour);
    }

    private void innerHandleSave(string name, string icon, string colour)
    {
        WaypointDictionary.registerConfig(name, icon, colour);
        capi.Logger.Event("Handle inner save");
        capi.ShowChatMessage("WAYPOINT SAVE INTERCEPTED!");
    }
}

//Trigger on GuiDialogEditWaypoint.onSave()
[HarmonyPatch(typeof(GuiDialogEditWayPoint), "onSave")]
public static class WaypointEditPatch
{
    [HarmonyPostfix]
    public static void Postfix(GuiDialogEditWayPoint __instance)
    {
        Waypoint waypoint = __instance.Waypoint;
        EditWaypoint.handleSave(waypoint.Title.Trim('\"'), waypoint.Icon, ColorUtil.Int2Hex(waypoint.Color));
    }
}
