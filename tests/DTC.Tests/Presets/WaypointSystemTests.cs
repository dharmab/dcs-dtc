using DTC.New.Presets.V2.Aircrafts.A10.Systems;
using F15E = DTC.New.Presets.V2.Aircrafts.F15E.Systems;

namespace DTC.Tests.Presets;

/// <summary>
/// Tests the waypoint list operations behind the waypoint editor. The A-10C list allows
/// sequences 1 to 200.
/// </summary>
public class WaypointSystemTests
{
    private static WaypointSystem List(params int[] sequences)
    {
        var list = new WaypointSystem();
        foreach (var seq in sequences)
        {
            list.Waypoints.Add(new Waypoint { Sequence = seq, Name = "W" + seq });
        }
        return list;
    }

    private static int[] Sequences(WaypointSystem list)
    {
        return list.Waypoints.Select(w => w.Sequence).ToArray();
    }

    private static string[] Names(WaypointSystem list)
    {
        return list.Waypoints.Select(w => w.Name).ToArray();
    }

    [Fact]
    public void NewWaypointTakesTheSequenceAfterTheHighest()
    {
        Assert.Equal(1, List().GetNextSequence());
        Assert.Equal(6, List(1, 2, 5).GetNextSequence());

        var wpt = List(1, 2, 5).NewWaypoint();

        Assert.Equal(6, wpt.Sequence);
        Assert.Equal("STPT 6", wpt.Name);
    }

    [Fact]
    public void NextSequenceOfFirstGapFillsTheFirstGap()
    {
        Assert.Equal(1, List().GetNextSequenceOfFirstGap());
        Assert.Equal(3, List(1, 2, 5).GetNextSequenceOfFirstGap());
        Assert.Equal(4, List(1, 2, 3).GetNextSequenceOfFirstGap());
    }

    [Fact]
    public void NextSequenceFromSequenceSkipsSequencesInUse()
    {
        Assert.Equal(4, List(1, 2, 3, 5).GetNextSequenceFromSequence(2));
        Assert.Equal(10, List(1, 2, 3, 5).GetNextSequenceFromSequence(10));
    }

    [Fact]
    public void RemoveRenumbersTheRestOfTheBlock()
    {
        var list = List(1, 2, 3, 5, 6);

        list.Remove(list.Waypoints[1]);

        Assert.Equal(new[] { 1, 2, 5, 6 }, Sequences(list));
        Assert.Equal(new[] { "W1", "W3", "W5", "W6" }, Names(list));
    }

    [Fact]
    public void ShiftUpMovesARowIntoTheGapAbove()
    {
        var list = List(1, 2, 5);

        list.ShiftUp(new[] { 2 });
        list.ShiftUp(new[] { 1 });

        Assert.Equal(new[] { 1, 2, 4 }, Sequences(list));
    }

    [Fact]
    public void ShiftUpStopsAtTheFirstAllowedSequence()
    {
        var list = List(1);

        list.ShiftUp(new[] { 0 });

        Assert.Equal(new[] { 1 }, Sequences(list));
    }

    [Fact]
    public void ShiftDownMovesARowIntoTheGapBelow()
    {
        var list = List(1, 2, 5);

        list.ShiftDown(new[] { 0 });
        list.ShiftDown(new[] { 1 });
        list.ShiftDown(new[] { 2 });

        Assert.Equal(new[] { 1, 3, 6 }, Sequences(list));
    }

    [Fact]
    public void ReorderWithinABlockKeepsTheSequences()
    {
        var list = List(1, 2, 3);

        list.Reorder(0, 1, 2);

        Assert.Equal(new[] { "W2", "W1", "W3" }, Names(list));
        Assert.Equal(new[] { 1, 2, 3 }, Sequences(list));
    }

    [Fact]
    public void ReorderIntoAnotherBlockRenumbersBothBlocks()
    {
        var list = List(1, 2, 10, 11);

        list.Reorder(0, 2, 3);

        Assert.Equal(new[] { "W2", "W10", "W1", "W11" }, Names(list));
        // The moved waypoint gets the sequence number of the waypoint that it is inserted
        // before, and the sequence numbers of the rest of the block increase by 1.
        Assert.Equal(new[] { 1, 10, 11, 12 }, Sequences(list));
    }

    [Fact]
    public void ReorderBySequenceSortsTheList()
    {
        var list = List(5, 1, 3);

        list.ReorderBySequence();

        Assert.Equal(new[] { 1, 3, 5 }, Sequences(list));
    }

    [Fact]
    public void ImportReplacesOrAppendsWaypoints()
    {
        var source = List(1, 2, 3);
        var all = source.ExportWptsToJson();
        var some = source.ExportWptsToJson(new[] { 0, 2 });

        var replaced = List(7);
        replaced.ImportWptsFromJson(some);
        Assert.Equal(new[] { 1, 3 }, Sequences(replaced));

        var appended = List(7);
        appended.ImportWptsFromJson(all, replace: false);
        Assert.Equal(new[] { 7, 8, 9, 10 }, Sequences(appended));
        Assert.Equal(new[] { "W7", "W1", "W2", "W3" }, Names(appended));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("""{ "WaypointsOnClipboardList": [] }""")]
    public void ImportIgnoresInvalidClipboardText(string json)
    {
        var list = List(1);

        Assert.Null(list.LoadWptsFromJson(json));
        list.ImportWptsFromJson(json);

        Assert.Equal(new[] { 1 }, Sequences(list));
    }

    [Fact]
    public void FixWaypointsStartingAt0ShiftsEverySequenceUpByOne()
    {
        var zeroBased = List(0, 1, 5);
        var oneBased = List(1, 2);

        zeroBased.FixWaypointsStartingAt0();
        oneBased.FixWaypointsStartingAt0();

        Assert.Equal(new[] { 1, 2, 6 }, Sequences(zeroBased));
        Assert.Equal(new[] { 1, 2 }, Sequences(oneBased));
    }

    [Fact]
    public void SequenceQueries()
    {
        var list = List(2, 4);

        Assert.True(list.HasWaypoints());
        Assert.False(new WaypointSystem { Waypoints = null! }.HasWaypoints());
        Assert.Equal("W4", list.GetBySequence(4)!.Name);
        Assert.Null(list.GetBySequence(3));
        Assert.True(list.IsSequenceInUse(2));
        Assert.False(list.IsSequenceInUse(2, list.Waypoints[0]));
        Assert.Equal(2, list.FirstSequence());
        Assert.Equal(4, list.LastSequence());
        Assert.True(list.IsEqual(list.Waypoints[0], new Waypoint { Sequence = 2, Name = "W2" }));
        Assert.False(list.IsEqual(list.Waypoints[0], new Waypoint { Sequence = 2, Name = "X" }));
    }

    private static F15E.WaypointSystem Route(params (bool target, bool offset)[] points)
    {
        var route = new F15E.WaypointSystem("A");
        var seq = 1;
        foreach (var (target, offset) in points)
        {
            route.Add(
                new F15E.Waypoint
                {
                    Sequence = seq++,
                    Name = "P",
                    Target = target,
                    Offset = offset,
                }
            );
        }
        return route;
    }

    [Fact]
    public void F15EWaypointIdsNumberOffsetsAfterTheirWaypoint()
    {
        var route = Route(
            (false, false),
            (false, true),
            (true, false),
            (false, true),
            (false, false)
        );

        var ids = route.Waypoints.Select(w => w.Identifier.WaypointId);

        // The offsets of a target waypoint have its target flag and a leading zero.
        Assert.Equal(new[] { "1A", "1.1A", "2.A", "2.01A", "3A" }, ids);
        Assert.True(route.Waypoints[3].Target);
    }

    [Fact]
    public void F15EOffsetWithoutAWaypointBecomesAWaypoint()
    {
        var route = Route((false, true));

        Assert.False(route.Waypoints[0].Offset);
        Assert.Equal("1A", route.Waypoints[0].Identifier.WaypointId);
    }

    [Fact]
    public void F15EEighthOffsetBecomesAWaypoint()
    {
        var points = new List<(bool, bool)> { (false, false) };
        points.AddRange(Enumerable.Repeat((false, true), 8));

        var route = Route(points.ToArray());

        Assert.Equal("1.7A", route.Waypoints[7].Identifier.WaypointId);
        Assert.False(route.Waypoints[8].Offset);
        Assert.Equal("2A", route.Waypoints[8].Identifier.WaypointId);
    }

    [Fact]
    public void F15ERemovingAWaypointRemovesItsOffsets()
    {
        var route = Route((false, false), (false, true), (false, true), (false, false));

        route.Remove(route.Waypoints[0]);

        Assert.Single(route.Waypoints);
        Assert.Equal("1A", route.Waypoints[0].Identifier.WaypointId);
    }

    [Fact]
    public void F15EExtraDescriptionDescribesOffsets()
    {
        var bearing = new F15E.Waypoint
        {
            Offset = true,
            UseRelativeOffsetBearingAndRange = true,
            RelativeOffsetBearingAndRange = new F15E.RelativeOffsetBearingAndRange
            {
                Direction = 90,
                Range = 1.5M,
            },
        };
        var latLong = new F15E.Waypoint { Offset = true, UseRelativeOffsetLatLong = true };

        Assert.Equal("90°/1.5nm", bearing.ExtraDescription);
        Assert.Equal("", bearing.DisplayLatitude);
        Assert.Equal("Rel. Lat/Long", latLong.ExtraDescription);
        Assert.Equal("N1", latLong.DisplayLatitude);
        Assert.Equal("E1", latLong.DisplayLongitude);
    }
}
