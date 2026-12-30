using System;
using System.Collections.Generic;
using LudeonTK;
using RimWorld;
using Verse;

namespace TorannMagic.Campaign
{
    /// <summary>
    /// One-time New Year 2027 celebratory drop-pod gift from a passing ship.
    /// Delivered at most once per colony/save during the holiday window (2026-12-25 .. 2027-01-03).
    /// Zero overhead once delivered.
    /// </summary>
    public sealed class GameComponent_NewYear2027Gift : GameComponent
    {
        public static readonly DateTime HolidayWindowStart = new DateTime(2026, 12, 25);
        public static readonly DateTime HolidayWindowEnd = new DateTime(2027, 1, 3);

        public const int InitialDelayTicks = 2000;
        public const int RetryColonyCheckTicks = 500;
        public const int OutOfWindowRecheckTicks = 30000;

        public const int KnowledgeWoodCount = 300;
        public const int MedicineCount = 10;
        public const int RawMagicyteCount = 20;
        public const int ChocolateCount = 15;

        public static readonly string[] MainModClassBookDefNames =
        {
            "BookOfApothecary",
            "BookOfArcanist",
            "BookOfBard",
            "BookOfBladedancer",
            "BookOfChaos",
            "BookOfChronomancer",
            "BookOfCommander",
            "BookOfDeathKnight",
            "BookOfDemons",
            "BookOfDruid",
            "BookOfEarth",
            "BookOfEmpathy",
            "BookOfEnchanter",
            "BookOfFaceless",
            "BookOfGladiator",
            "BookOfGolemancy",
            "BookOfHeartOfFrost",
            "BookOfHemomancy",
            "BookOfInnerFire",
            "BookOfMagitech",
            "BookOfMonk",
            "BookOfNecromancer",
            "BookOfPriest",
            "BookOfPsionic",
            "BookOfRanger",
            "BookOfShadow",
            "BookOfShamanism",
            "BookOfSniper",
            "BookOfStormBorn",
            "BookOfSummoner",
            "BookOfSuperSoldier",
            "BookOfTheSun",
            "BookOfValiant"
        };

        private bool delivered;
        private int nextCheckTick;

        public bool Delivered => delivered;

        public GameComponent_NewYear2027Gift(Game game) : base()
        {
        }

        public static GameComponent_NewYear2027Gift Instance =>
            Current.Game?.GetComponent<GameComponent_NewYear2027Gift>();

        public static bool IsInHolidayWindow(DateTime localNow)
        {
            DateTime date = localNow.Date;
            return date >= HolidayWindowStart && date <= HolidayWindowEnd;
        }

        public override void StartedNewGame()
        {
            base.StartedNewGame();
            ScheduleDelay(InitialDelayTicks);
        }

        public override void LoadedGame()
        {
            base.LoadedGame();
            if (!delivered)
                ScheduleDelay(InitialDelayTicks);
        }

        private void ScheduleDelay(int ticks)
        {
            int now = Find.TickManager?.TicksGame ?? 0;
            int target = now + Math.Max(1, ticks);
            if (nextCheckTick < target)
                nextCheckTick = target;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref delivered, "tmNewYear2027GiftDelivered", false);
            Scribe_Values.Look(ref nextCheckTick, "tmNewYear2027NextCheckTick", 0);
        }

        public override void GameComponentTick()
        {
            if (delivered)
                return;

            int now = Find.TickManager?.TicksGame ?? 0;
            if (now < nextCheckTick)
                return;

            if (!IsInHolidayWindow(DateTime.Now))
            {
                nextCheckTick = now + OutOfWindowRecheckTicks;
                return;
            }

            Map home = FindPrimaryColonyMap();
            if (home == null)
            {
                nextCheckTick = now + RetryColonyCheckTicks;
                return;
            }

            if (!TryDeliverGift(home, force: false))
                nextCheckTick = now + RetryColonyCheckTicks;
        }

        private static Map FindPrimaryColonyMap()
        {
            Map home = Find.AnyPlayerHomeMap;
            if (home == null)
                return null;

            // Wait until the colony actually has at least one living player colonist on the map.
            var colonists = home.mapPawns?.FreeColonistsSpawned;
            if (colonists == null || colonists.Count == 0)
                return null;

            return home;
        }

        public static List<ThingDef> AvailableClassBooks()
        {
            var result = new List<ThingDef>(MainModClassBookDefNames.Length);
            for (int i = 0; i < MainModClassBookDefNames.Length; i++)
            {
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(MainModClassBookDefNames[i]);
                if (def != null && def.thingClass != null)
                    result.Add(def);
            }
            return result;
        }

        public static List<Thing> BuildGiftItems(out ThingDef chosenBookDef, ThingDef forcedBookDef = null)
        {
            var items = new List<Thing>();
            chosenBookDef = null;

            AddStacked(items, "TM_KnowledgeWood", KnowledgeWoodCount);

            ThingDef bookDef = forcedBookDef;
            if (bookDef == null)
            {
                var books = AvailableClassBooks();
                if (books.Count > 0)
                    bookDef = books[Rand.Range(0, books.Count)];
            }
            if (bookDef != null && bookDef.thingClass != null)
            {
                Thing book = ThingMaker.MakeThing(bookDef, bookDef.MadeFromStuff ? GenStuff.DefaultStuffFor(bookDef) : null);
                book.stackCount = 1;
                items.Add(book);
                chosenBookDef = bookDef;
            }

            AddStacked(items, "MedicineIndustrial", MedicineCount);
            AddStacked(items, "RawMagicyte", RawMagicyteCount);
            AddStacked(items, "Chocolate", ChocolateCount);

            return items;
        }

        private static void AddStacked(List<Thing> items, string defName, int totalCount)
        {
            if (totalCount <= 0)
                return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def == null || def.thingClass == null)
                return;

            int remaining = totalCount;
            int stackLimit = Math.Max(1, def.stackLimit);
            while (remaining > 0)
            {
                int chunk = Math.Min(remaining, stackLimit);
                Thing thing = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
                thing.stackCount = chunk;
                items.Add(thing);
                remaining -= chunk;
            }
        }

        public bool TryDeliverGift(Map map, bool force)
        {
            if (map == null || (!force && delivered))
                return false;

            List<Thing> things = BuildGiftItems(out ThingDef chosenBookDef);
            if (things.Count == 0)
                return false;

            IntVec3 dropSpot = DropCellFinder.TradeDropSpot(map);
            if (!dropSpot.IsValid || !dropSpot.InBounds(map))
                dropSpot = map.Center;

            try
            {
                DropPodUtility.DropThingsNear(
                    dropSpot,
                    map,
                    things,
                    openDelay: 110,
                    canInstaDropDuringInit: false,
                    leaveSlag: false,
                    canRoofPunch: false,
                    forbid: false,
                    allowFogged: false,
                    faction: Faction.OfPlayer);
            }
            catch (Exception ex)
            {
                Log.Warning("[RWoM] New Year 2027 drop pod fallback to direct placement: " + ex.Message);
                for (int i = 0; i < things.Count; i++)
                    GenPlace.TryPlaceThing(things[i], dropSpot, map, ThingPlaceMode.Near);
            }

            if (Find.LetterStack != null)
            {
                string bookLabel = chosenBookDef != null ? chosenBookDef.LabelCap.ToString() : "—";
                Find.LetterStack.ReceiveLetter(
                    "TM_NewYear2027_Title".Translate(),
                    "TM_NewYear2027_Body".Translate(bookLabel),
                    LetterDefOf.PositiveEvent,
                    new LookTargets(dropSpot, map));
            }

            delivered = true;
            return true;
        }

        [DebugAction("RWoM", "Trigger New Year 2027 Gift", actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void DebugTriggerNewYear2027Gift()
        {
            var inst = Instance;
            Map map = Find.CurrentMap ?? Find.AnyPlayerHomeMap;
            if (inst == null || map == null)
                return;
            inst.TryDeliverGift(map, force: true);
        }
    }
}
