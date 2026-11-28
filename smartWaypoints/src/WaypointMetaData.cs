using System;

namespace smartWaypoints.src;

public class WaypointMetaData
{
    public string icon;

    public string colour;

    public static WaypointMetaData of(string icon, string colour)
    {
        WaypointMetaData wmd = new WaypointMetaData() {icon = icon, colour = colour};

        return wmd;
    }
}
