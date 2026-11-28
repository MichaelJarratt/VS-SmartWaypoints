using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Vintagestory.API.Client;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace smartWaypoints;

public class EditWaypoint
{
    private Harmony harmony;

    private ICoreClientAPI capi;

    private static EditWaypoint instance;

    // public static void init(Harmony harmony)
    // {
    //     EditWaypoint.harmony = harmony;
    // }
    
    public EditWaypoint(ICoreClientAPI api, Harmony harmony)
    {
        this.harmony = harmony;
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


[HarmonyPatch(typeof(GuiDialogEditWayPoint), "onSave")]
public static class WaypointEditPatch
{
    [HarmonyPostfix]
    public static void Postfix(GuiDialogEditWayPoint __instance)
    {
        // Get the waypoint being edited
        Waypoint waypoint = __instance.Waypoint;
        EditWaypoint.handleSave(waypoint.Title.Trim('\"'), waypoint.Icon, ColorUtil.Int2Hex(waypoint.Color));

        // Get its index in the waypoint collection
        int index = __instance.WpIndex;

        // Your code here
    }
}

[HarmonyPatch(typeof(GuiDialogAddWayPoint), "OnSave")]
public static class WaypointAddPatch
{
    [HarmonyPostfix]
    public static void Postfix(GuiDialogAddWayPoint __instance)
    {
        // string name = SingleComposer.GetTextInput(nameInputId).GetText();
        // EditWaypoint.handleSave();
        // Get the waypoint being edited
        // Waypoint waypoint = __instance.Waypoint;

        // Get its index in the waypoint collection
        // int index = __instance.WpIndex;

        // Your code here
    }
}