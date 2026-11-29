using System;
using System.Globalization;
using smartWaypoints.src;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;

namespace smartWaypoints;

internal class HotkeyHandler
{
    private const string HotKeyCode = "quickwaypoint_create";
    private readonly ICoreClientAPI capi;

    //help message will only be displayed in the first instance
    private bool showHelpMessage = true;

    public HotkeyHandler(ICoreClientAPI api)
    {
        capi = api;

        capi.Input.RegisterHotKey(HotKeyCode, "Quickly Create a Waypoint", GlKeys.I, HotkeyType.GUIOrOtherControls, altPressed: false, ctrlPressed: false, shiftPressed: false);
        capi.Input.SetHotKeyHandler(HotKeyCode, OnKeyPress);
    }

    internal bool OnKeyPress(KeyCombination keyCombination)
    {
        try
        {
            return InnerOnKeyPress();
        }
        catch (Exception e)
        {
            capi.Logger.Error(e);
            return false;
        }
    }

    internal bool InnerOnKeyPress()
    {
        if (IsMapDisallowed())
        {
            capi.Logger.Log(EnumLogType.Debug, "Attempted to make a waypoint, but map is disabled on this server.");
            capi.ShowChatMessage("QuickWaypoint: map is not allowed.");
            return false;
        }

        var currentEntity = capi.World.Player.CurrentEntitySelection;
        if (currentEntity != null)
        {
            var command = CreateWaypointCommandForEntity(currentEntity);
            capi.SendChatMessage(command, GlobalConstants.AllChatGroups);
            return true;
        }

        var currentBlock = capi.World.Player.CurrentBlockSelection;
        if (currentBlock != null)
        {
            var command = CreateWaypointCommandForBlock(currentBlock);
            capi.SendChatMessage(command, GlobalConstants.AllChatGroups);
            return true;
        }
        capi.Logger.Log(EnumLogType.Debug, "Attempted to make a waypoint, but nothing was selected.");
        capi.ShowChatMessage("QuickWaypoint: nothing selected. Try looking at an entity or a block.");
        return false;
    }

    internal string CreateWaypointCommandForEntity(EntitySelection selection)
    {
        string name;
        
        var code = selection.Entity.Code.FirstPathPart();
        if (code.StartsWith("trader"))
        {
            string path = selection.Entity.Code.Path;
            string traderType = path.Split("-")[2];
            name = string.Format("{0} Trader", traderType);
        }
        else //Anything other than a trader
        {
            name = cleanQuotations(selection.Entity.GetName());   
        }
        var x = selection.Position.X.ToString(CultureInfo.InvariantCulture);
        var y = selection.Position.Y.ToString(CultureInfo.InvariantCulture);
        var z = selection.Position.Z.ToString(CultureInfo.InvariantCulture);
        var pinned = false;

        var (icon, colour) = WaypointDictionary.getInstance().getConfigOrDefault(name);
        checkHelpMessage(name, icon, colour);

        return $"/waypoint addati {icon} ={x} ={y} ={z} {pinned} {colour} \"{name}\"";
    }

    internal string CreateWaypointCommandForBlock(BlockSelection selection)
    {
        var name = cleanQuotations(selection.Block.GetPlacedBlockName(capi.World, selection.Position));
        var x = selection.Position.X.ToString(CultureInfo.InvariantCulture);
        var y = selection.Position.Y.ToString(CultureInfo.InvariantCulture);
        var z = selection.Position.Z.ToString(CultureInfo.InvariantCulture);
        var pinned = false;

        var (icon, colour) = WaypointDictionary.getInstance().getConfigOrDefault(name);
        checkHelpMessage(name, icon, colour);

        return $"/waypoint addati {icon} ={x} ={y} ={z} {pinned} {colour} \"{name}\"";
    }

    private void checkHelpMessage(string name, string icon, string colour)
    {
        if (SmartWaypointConstants.defaultIcon.Equals(icon) && SmartWaypointConstants.defaultColour.Equals(colour) && showHelpMessage)
        {
            showHelpMessage = false;
            capi.ShowChatMessage(String.Format("Block/Entity \"{0}\" dosn't have a smart waypoint configuration yet.", name));
            capi.ShowChatMessage(String.Format("Edit the waypoint with your chosen icon and colour, and future smart waypoints for \"{0}\" will look the same!", name));
            capi.ShowChatMessage("This message won't be shown again for the rest of the play session.");
        }
    }

    private bool IsMapDisallowed()
    {
        if (!capi.World.Config.GetBool("allowMap", true))
        {
            return true;
        }

        return false;
    }

    private string cleanQuotations(string name)
    {
        return name.Trim('"');
    }
}
