using System.Reflection;
using System.Runtime.Serialization;
using TorannMagic.Enchantment;
using Verse;

namespace RWoM.RegressionTests;

internal static class WinterChillEnchantedItemTests
{
    private sealed class TestEnchantedComp : HediffComp_EnchantedItem
    {
        public int PostInitCalls;
        public int ActionTickCalls;

        public override void PostInitialize()
        {
            PostInitCalls++;
            hediffActionRate = 300;
        }

        public override void HediffActionTick()
        {
            ActionTickCalls++;
        }
    }

    public static IEnumerable<TestCase> Cases()
    {
        yield return new("WinterChill.CoolingFloorAndMageGate", CoolingFloorAndMageGate);
        yield return new("WinterChill.EnchantedItemPostInitializeAndLegacyRepair", EnchantedItemPostInitializeAndLegacyRepair);
    }

    private static void CoolingFloorAndMageGate(RuntimeFixture f)
    {
        var method = typeof(HediffComp_EnchantedItem).Assembly
            .GetType("TorannMagic.Enchantment.HediffComp_WinterChill", throwOnError: true)!
            .GetMethod("ShouldPushCooling", BindingFlags.NonPublic | BindingFlags.Static)!;

        bool ShouldCool(float temp, bool isMage) => (bool)method.Invoke(null, [temp, isMage])!;

        Check.Equal(false, ShouldCool(21f, false), "Non-mage does not push cooling");
        Check.Equal(false, ShouldCool(-10f, true), "Exact floor -10C stops cooling");
        Check.Equal(false, ShouldCool(-25f, true), "Below floor -25C stops cooling");
        Check.Equal(false, ShouldCool(-250f, true), "Extreme cold -250C stops cooling");
        Check.Equal(false, ShouldCool(float.NaN, true), "NaN temperature rejected");
        Check.Equal(false, ShouldCool(float.NegativeInfinity, true), "Infinite temperature rejected");
        Check.Equal(true, ShouldCool(-9.5f, true), "Mage cools above floor (-9.5C)");
        Check.Equal(true, ShouldCool(21f, true), "Mage cools warm room (21C)");
    }

    private static void EnchantedItemPostInitializeAndLegacyRepair(RuntimeFixture f)
    {
        var comp = new TestEnchantedComp();
        var parent = (HediffWithComps)FormatterServices.GetUninitializedObject(typeof(HediffWithComps));
        var pawn = (Pawn)FormatterServices.GetUninitializedObject(typeof(Pawn));
        typeof(Hediff).GetField("pawn", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(parent, pawn);
        typeof(HediffComp).GetField("parent", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(comp, parent);

        var prevGame = Current.Game;
        var prevMode = Scribe.mode;
        try
        {
            var game = (Game)FormatterServices.GetUninitializedObject(typeof(Game));
            var tm = new TickManager();
            typeof(Game).GetField("tickManager", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)!.SetValue(game, tm);
            typeof(TickManager).GetField("ticksGameInt", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(tm, 301);
            Current.Game = game;

            float sev = 0f;
            comp.CompPostTick(ref sev);
            Check.Equal(false, comp.initialized, "Unspawned pawn stays uninitialized");
            Check.Equal(0, comp.PostInitCalls, "PostInitialize skipped while unspawned");
            Check.Equal(0, comp.ActionTickCalls, "HediffActionTick suppressed while uninitialized");

            // Verify PostLoadInit repairs legacy saves stuck with initialized=true and hediffActionRate=1
            comp.initialized = true;
            comp.hediffActionRate = 1;
            Scribe.mode = LoadSaveMode.PostLoadInit;
            comp.CompExposeData();
            Check.Equal(false, comp.initialized, "Legacy stuck subclass resets initialized on PostLoadInit");

            // Direct base class instance should not reset initialized
            var baseComp = new HediffComp_EnchantedItem { initialized = true, hediffActionRate = 1 };
            baseComp.CompExposeData();
            Check.Equal(true, baseComp.initialized, "Base HediffComp_EnchantedItem keeps initialized=true");

            // Verify constants and direct Initialize guard
            Scribe.mode = prevMode;
            Check.Equal(300, HediffComp_WinterChillDefaultRate(), "WinterChill action rate constant is 300");
            Check.Equal(-10f, HediffComp_WinterChillMinTemp(), "WinterChill floor constant is -10C");
            var initMethod = typeof(HediffComp_EnchantedItem).GetMethod("Initialize", BindingFlags.NonPublic | BindingFlags.Instance)!;
            initMethod.Invoke(comp, null);
            Check.Equal(false, comp.initialized, "Direct Initialize still skips unspawned pawn");
        }
        finally
        {
            Scribe.mode = prevMode;
            Current.Game = prevGame;
        }
    }

    private static int HediffComp_WinterChillDefaultRate()
    {
        var t = typeof(HediffComp_EnchantedItem).Assembly.GetType("TorannMagic.Enchantment.HediffComp_WinterChill", throwOnError: true)!;
        return (int)t.GetField("DefaultActionRate", BindingFlags.Public | BindingFlags.Static)!.GetRawConstantValue()!;
    }

    private static float HediffComp_WinterChillMinTemp()
    {
        var t = typeof(HediffComp_EnchantedItem).Assembly.GetType("TorannMagic.Enchantment.HediffComp_WinterChill", throwOnError: true)!;
        return (float)t.GetField("MinRoomTemperatureCelsius", BindingFlags.Public | BindingFlags.Static)!.GetRawConstantValue()!;
    }
}
