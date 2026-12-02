namespace AoC.Y2026.D02;

public class Solution : SolutionBase
{
    public override void Run()
    {
        var waypoints = ReadInputAsText()
            .Select(ParseWaypoint)
            .ToList();

        Log(CalculateTravelDistance(waypoints));
        Log(CalculateRearrangedTravelDistance(waypoints));
    }

    private static int CalculateTravelDistance(List<Waypoint> waypoints)
    {
        var current = Waypoint.Red;
        var travelled = 0;

        foreach (var waypoint in waypoints)
        {
            travelled += DistanceToNext(current, waypoint);
            current = waypoint;
        }

        return travelled;
    }

    private static int CalculateRearrangedTravelDistance(List<Waypoint> waypoints)
    {
        var upcoming = waypoints.CountBy(x => x).ToList();

        var current = Waypoint.Red;
        var travelled = 0;

        while (upcoming.Count > 0)
        {
            var (next, count) = ConsumeNextFurthestWaypoint(current, upcoming, out var distance);

            travelled += distance;
            travelled += (int)Waypoint.Count * (count - 1);

            current = next;
        }

        return travelled;
    }

    private static KeyValuePair<Waypoint, int> ConsumeNextFurthestWaypoint(Waypoint start,
        List<KeyValuePair<Waypoint, int>> waypointCounts, out int distance)
    {
        distance = DistanceToNext(start, waypointCounts[0].Key);
        var index = 0;

        for (var i = 1; i < waypointCounts.Count; i++)
        {
            var next = waypointCounts[i].Key;
            var nextDistance = DistanceToNext(start, next);
            if (nextDistance > distance)
            {
                distance = nextDistance;
                index = i;
            }
        }

        var waypointCount = waypointCounts[index];
        waypointCounts.RemoveAt(index);
        return waypointCount;
    }

    private static int DistanceToNext(Waypoint start, Waypoint end)
    {
        return start >= end
            ? Waypoint.Count - start + (int)end
            : end - start;
    }

    private static Waypoint ParseWaypoint(char c)
    {
        return c switch
        {
            'r' => Waypoint.Red,
            'o' => Waypoint.Orange,
            'y' => Waypoint.Yellow,
            'g' => Waypoint.Green,
            'b' => Waypoint.Blue,
            'v' => Waypoint.Violet
        };
    }

    private enum Waypoint
    {
        Red,
        Orange,
        Yellow,
        Green,
        Blue,
        Violet,

        Count
    }
}