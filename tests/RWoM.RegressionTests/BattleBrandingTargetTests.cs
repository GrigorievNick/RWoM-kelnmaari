using System.Runtime.CompilerServices;
using TorannMagic;
using Verse;

namespace RWoM.RegressionTests;

internal static class BattleBrandingTargetTests
{
    public static IEnumerable<TestCase> Cases()
    {
        yield return new("BattleBranding.Targets.DefaultsAndOldSaves", Defaults);
        yield return new("BattleBranding.Targets.ParseToleratesPartialAndBadCodes", Partial);
        yield return new("BattleBranding.Targets.MoveAndEncodeRoundTrip", MoveRoundTrip);
        yield return new("BattleBranding.Targets.PerBranderRulesDoNotChangeDefault", PerBrander);
        yield return new("BattleBranding.Targets.PriorityBeatsDistance", Priority);
        yield return new("BattleBranding.Targets.SpreadKeyOrder", SpreadOrder);
    }

    static string Order(BattleBrandTargetRules r) => string.Join(",", r.order);

    static void Defaults(RuntimeFixture _)
    {
        var d = BattleBrandTargetRules.Default;
        Check.Equal("Pawns,Golems,Automatons,Animals", Order(d), "default priority");
        Check.Equal(true, d.Allows(BattleBrandTarget.Pawns), "pawns allowed by default");
        Check.Equal(true, d.Allows(BattleBrandTarget.Golems), "golems allowed by default");
        Check.Equal(true, d.Allows(BattleBrandTarget.Automatons), "automatons allowed by default (drafted mechanoids keep working)");
        Check.Equal(false, d.Allows(BattleBrandTarget.Animals), "animals denied by default");
        Check.Equal("P,G,A,-N", d.Encode(), "default code");
        Check.Equal("P,G,A,-N", BattleBrandTargetRules.Parse(null).Encode(), "old save without rules gets the default");
        Check.Equal("P,G,A,-N", BattleBrandTargetRules.Parse("").Encode(), "empty code gets the default");
    }

    static void Partial(RuntimeFixture _)
    {
        var r = BattleBrandTargetRules.Parse("N, -P,X,N,-?");
        Check.Equal("Animals,Pawns,Golems,Automatons", Order(r), "listed kinds first, missing kinds in default order");
        Check.Equal(true, r.Allows(BattleBrandTarget.Animals), "listed animals allowed");
        Check.Equal(false, r.Allows(BattleBrandTarget.Pawns), "listed pawns denied");
        Check.Equal(true, r.Allows(BattleBrandTarget.Golems), "missing golems keep the default flag");
        Check.Equal(0, r.RankOf(BattleBrandTarget.Animals), "rank follows order");
        Check.Equal(3, r.RankOf(BattleBrandTarget.Automatons), "rank follows order");
    }

    static void MoveRoundTrip(RuntimeFixture _)
    {
        var r = BattleBrandTargetRules.Default.Copy();
        Check.Equal(true, r.Move(BattleBrandTarget.Animals, -1), "animals move up");
        Check.Equal(false, r.Move(BattleBrandTarget.Pawns, -1), "top kind can't move up");
        Check.Equal(false, r.Move(BattleBrandTarget.Automatons, 1), "bottom kind can't move down");
        Check.Equal("P,G,-N,A", r.Encode(), "moved order saved");
        Check.Equal(r.Encode(), BattleBrandTargetRules.Parse(r.Encode()).Encode(), "code round trip");
        Check.Equal("P,G,A,-N", BattleBrandTargetRules.Default.Encode(), "copy leaves the default untouched");
    }

    static Pawn FakePawn(int id)
    {
        var p = (Pawn)RuntimeHelpers.GetUninitializedObject(typeof(Pawn));
        p.def = (ThingDef)RuntimeHelpers.GetUninitializedObject(typeof(ThingDef));
        p.def.defName = "TestBrander";
        p.thingIDNumber = id;
        return p;
    }

    static void PerBrander(RuntimeFixture _)
    {
        var state = new GameComponent_BattleBrandingTargets(null!);
        Pawn a = FakePawn(1), b = FakePawn(2);
        Check.Same(BattleBrandTargetRules.Default, state.RulesFor(a), "unset brander uses the default");
        state.SetAllowed(a, BattleBrandTarget.Animals, true);
        state.Move(a, BattleBrandTarget.Golems, -1);
        Check.Equal("G,P,A,N", state.RulesFor(a).Encode(), "brander's own rules");
        Check.Equal("P,G,A,-N", state.RulesFor(b).Encode(), "other branders keep the default");
        Check.Equal("P,G,A,-N", BattleBrandTargetRules.Default.Encode(), "default never modified");
    }

    static void Priority(RuntimeFixture _)
    {
        Pawn near = FakePawn(10), far = FakePawn(11), mid = FakePawn(12);
        var pawns = new List<Pawn> { near, far, mid };
        var keys = new List<long>
        {
            BattleBranding.TargetKey(1, 4),    // near, lower-priority group
            BattleBranding.TargetKey(0, 1600), // far, top group
            BattleBranding.TargetKey(0, 100),  // mid, top group
        };
        BattleBranding.SortByKey(pawns, keys);
        Check.Same(mid, pawns[0], "top group first, nearest within it");
        Check.Same(far, pawns[1], "then the rest of the top group");
        Check.Same(near, pawns[2], "a nearer pawn of a lower group comes after");
    }

    static void SpreadOrder(RuntimeFixture _)
    {
        Pawn lowRankNear = FakePawn(20), topOneBrandNear = FakePawn(21), topZeroBrandsFar = FakePawn(22), topZeroBrandsNear = FakePawn(23);
        var pawns = new List<Pawn> { lowRankNear, topOneBrandNear, topZeroBrandsFar, topZeroBrandsNear };
        var keys = new List<long>
        {
            BattleBranding.SpreadTargetKey(1, 0, 1),
            BattleBranding.SpreadTargetKey(0, 1, 4),
            BattleBranding.SpreadTargetKey(0, 0, 100),
            BattleBranding.SpreadTargetKey(0, 0, 25),
        };
        BattleBranding.SortByKey(pawns, keys);
        Check.Same(topZeroBrandsNear, pawns[0], "top group, fewest brands, nearest");
        Check.Same(topZeroBrandsFar, pawns[1], "top group, fewest brands, farther");
        Check.Same(topOneBrandNear, pawns[2], "top group, more brands even if nearer");
        Check.Same(lowRankNear, pawns[3], "lower group after top group");
    }
}
