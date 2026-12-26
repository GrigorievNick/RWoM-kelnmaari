using RimWorld;
using Verse;

namespace TorannMagic.Enchantment
{
    [StaticConstructorOnStartup]
    class HediffComp_WinterChill : HediffComp_EnchantedItem
    {
        public const int DefaultActionRate = 300;
        public const float CoolingHeatEnergy = -13f;
        public const float MinRoomTemperatureCelsius = -10f;

        internal static bool ShouldPushCooling(float currentCellTempCelsius, bool isMagicUser)
        {
            return isMagicUser
                && !float.IsNaN(currentCellTempCelsius)
                && !float.IsInfinity(currentCellTempCelsius)
                && currentCellTempCelsius > MinRoomTemperatureCelsius;
        }

        public override void PostInitialize()
        {
            this.hediffActionRate = DefaultActionRate;
        }

        public override void HediffActionTick()
        {
            if (Pawn.health.hediffSet.HasHediff(HediffDefOf.Heatstroke))
            {
                Hediff hd = Pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Heatstroke);
                Pawn.health.RemoveHediff(hd);
            }
            if (Pawn.Map != null && Pawn.Spawned)
            {
                CompAbilityUserMagic compMagic = Pawn.GetCompAbilityUserMagic();
                bool isMage = compMagic != null && compMagic.IsMagicUser;
                if (GenTemperature.TryGetTemperatureForCell(Pawn.Position, Pawn.MapHeld, out float cellTemp)
                    && ShouldPushCooling(cellTemp, isMage))
                {
                    GenTemperature.PushHeat(Pawn.Position, Pawn.MapHeld, CoolingHeatEnergy);
                }
            }
        }
    }
}
