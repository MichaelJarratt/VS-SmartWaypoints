using System;
using System.Globalization;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;

namespace smartWaypoints;

internal class HotkeyHandler
{
    private const string HotKeyCode = "quickwaypoint_create";
    private readonly ICoreClientAPI _api;

    public HotkeyHandler(ICoreClientAPI api)
    {
        _api = api;

        _api.Input.RegisterHotKey(HotKeyCode, "Quickly Create a Waypoint", GlKeys.I, HotkeyType.GUIOrOtherControls, altPressed: false, ctrlPressed: false, shiftPressed: false);
        _api.Input.SetHotKeyHandler(HotKeyCode, OnKeyPress);
    }

    internal bool OnKeyPress(KeyCombination keyCombination)
    {
        try
        {
            // var (icon, colour) = WaypointDictionary.getConfigOrNull("test");
            // _api.Logger.Event(String.Format("Test: Icon = {0}, colour = {1}", icon, colour));
            return InnerOnKeyPress();
        }
        catch (Exception e)
        {
            _api.Logger.Error(e);
            return false;
        }
    }

    internal bool InnerOnKeyPress()
    {
        if (IsMapDisallowed())
        {
            _api.Logger.Log(EnumLogType.Debug, "Attempted to make a waypoint, but map is disabled on this server.");
            _api.ShowChatMessage("QuickWaypoint: map is not allowed.");
            return false;
        }

        var currentEntity = _api.World.Player.CurrentEntitySelection;
        if (currentEntity != null)
        {
            var command = CreateWaypointCommandForEntity(currentEntity);
            _api.SendChatMessage(command, GlobalConstants.AllChatGroups);
            return true;
        }

        var currentBlock = _api.World.Player.CurrentBlockSelection;
        if (currentBlock != null)
        {
            var command = CreateWaypointCommandForBlock(currentBlock);
            _api.SendChatMessage(command, GlobalConstants.AllChatGroups);
            return true;
        }
        _api.Logger.Log(EnumLogType.Debug, "Attempted to make a waypoint, but nothing was selected.");
        _api.ShowChatMessage("QuickWaypoint: nothing selected. Try looking at an entity or a block.");
        return false;
    }

    internal string CreateWaypointCommandForEntity(EntitySelection selection)
    {
        var x = selection.Position.X.ToString(CultureInfo.InvariantCulture);
        var y = selection.Position.Y.ToString(CultureInfo.InvariantCulture);
        var z = selection.Position.Z.ToString(CultureInfo.InvariantCulture);
        var pinned = false;
        // var (name, icon, color) = EntityToWaypoint.GetNameIconAndColor(selection);

        // (selection.Entity.GetName(), "circle", VectorRgb.FromHexRgb(0xFFFFFF)

        var name = cleanQuotations(selection.Entity.GetName());
        // var icon = "circle";
        // var color = VectorRgb.FromHexRgb(0xFFFFFF);
        var (icon, colour) = WaypointDictionary.getConfigOrNull(name);

        // return $"/waypoint addati {icon} ={x} ={y} ={z} {pinned} #{color.ToArgbHexString()} \"{name}\"";

        return $"/waypoint addati {icon} ={x} ={y} ={z} {pinned} colour \"{name}\"";
    }

    internal string CreateWaypointCommandForBlock(BlockSelection selection)
    {
        var name = cleanQuotations(selection.Block.GetPlacedBlockName(_api.World, selection.Position));
        var x = selection.Position.X.ToString(CultureInfo.InvariantCulture);
        var y = selection.Position.Y.ToString(CultureInfo.InvariantCulture);
        var z = selection.Position.Z.ToString(CultureInfo.InvariantCulture);
        var pinned = false;
        // var (icon, color) = BlockToWaypoint.GetIconAndColor(_api, selection);

        // var icon = "circle";
        // var color = VectorRgb.FromHexRgb(0xFFFFFF);

        var (icon, colour) = WaypointDictionary.getConfigOrNull(name);

        // return $"/waypoint addati {icon} ={x} ={y} ={z} {pinned} #{color.ToArgbHexString()} \"{name}\"";
        return $"/waypoint addati {icon} ={x} ={y} ={z} {pinned} {colour} \"{name}\"";
    }

    private bool IsMapDisallowed()
    {
        if (!_api.World.Config.GetBool("allowMap", true))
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
