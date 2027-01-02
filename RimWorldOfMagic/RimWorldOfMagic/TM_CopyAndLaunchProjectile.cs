using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;
using RimWorld;
using UnityEngine;

namespace TorannMagic
{
    public class TM_CopyAndLaunchProjectile : Projectile
    {
        [ThreadStatic] private static int nextSoldierRank;
        [ThreadStatic] private static float nextSoldierDamageFactor = 1f;

        internal static void LaunchSoldierRound(string skill, ThingDef projectileDef, Pawn pawn, LocalTargetInfo target, LocalTargetInfo intendedTarget, ProjectileHitFlags flags, Thing equipment, float damageFactor = 1f)
        {
            var owner = ClassProgression.SuperSoldierMartialPath.Owner(pawn) ?? pawn;
            int previous = nextSoldierRank;
            float previousFactor = nextSoldierDamageFactor;
            try
            {
                nextSoldierRank = ClassProgression.FiniteSkillTrees.Rank(owner, skill, 0);
                nextSoldierDamageFactor = damageFactor > 0f ? damageFactor : 1f;
                CopyAndLaunchThing(projectileDef, pawn, target, intendedTarget, flags, equipment);
            }
            finally { nextSoldierRank = previous; nextSoldierDamageFactor = previousFactor; }
        }
        public static void CopyAndLaunchThing(ThingDef projectileToCopy, Thing launcher, LocalTargetInfo target, LocalTargetInfo intendedTarget, ProjectileHitFlags hitFlags, Thing equipment = null)
        {
            int soldierRank = nextSoldierRank;
            float soldierDamageFactor = nextSoldierDamageFactor > 0f ? nextSoldierDamageFactor : 1f;
            nextSoldierRank = 0;
            nextSoldierDamageFactor = 1f;
            Projectile newProjectile = (Projectile)GenSpawn.Spawn(projectileToCopy, launcher.Position, launcher.Map, WipeMode.Vanish);
            if (newProjectile != null && newProjectile is Projectile)
            {
                ClassProgression.FiniteSoldierRound.Set(newProjectile, soldierRank, soldierDamageFactor);
                newProjectile.Launch(launcher, target, intendedTarget, hitFlags, false, equipment);
            }            
        }

        public static void CopyAndLaunchThingFromPosition(ThingDef projectileToCopy, Thing launcher, IntVec3 fromPosition, Map map, LocalTargetInfo target, LocalTargetInfo intendedTarget, ProjectileHitFlags hitFlags, Thing equipment = null)
        {
            Projectile newProjectile = (Projectile)GenSpawn.Spawn(projectileToCopy, fromPosition, map, WipeMode.Vanish);
            if (newProjectile != null && newProjectile is Projectile)
            {
                newProjectile.Launch(launcher, target, intendedTarget, hitFlags, false, equipment);
            }            
        }

        public static void CopyAndLaunchProjectile(Projectile projectileToCopy, Thing launcher, LocalTargetInfo target, LocalTargetInfo intendedTarget, ProjectileHitFlags hitFlags, Thing equipment = null)
        {
            if (projectileToCopy != null && projectileToCopy is Projectile)
            {
                Projectile newProjectile = (Projectile)GenSpawn.Spawn(projectileToCopy, launcher.Position, launcher.Map, WipeMode.Vanish);
                newProjectile.Launch(launcher, target, intendedTarget, hitFlags, false, equipment);
            }
        }

        public static void CopyAndLaunchProjectileFromPosition(Projectile projectileToCopy, Thing launcher, IntVec3 fromPosition, LocalTargetInfo target, LocalTargetInfo intendedTarget, ProjectileHitFlags hitFlags, Thing equipment = null)
        {
            if (projectileToCopy != null && projectileToCopy is Projectile)
            {
                Projectile newProjectile = (Projectile)GenSpawn.Spawn(projectileToCopy, fromPosition, launcher.Map, WipeMode.Vanish);
                newProjectile.Launch(launcher, target, intendedTarget, hitFlags, false, equipment);
            }
        }
    }
}
