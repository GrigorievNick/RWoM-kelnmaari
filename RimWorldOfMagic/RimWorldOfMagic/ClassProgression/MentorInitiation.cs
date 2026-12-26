using System.Collections.Generic;
using System.Linq;
using RimWorld;
using TorannMagic.TMDefs;
using Verse;

namespace TorannMagic.ClassProgression
{
    /// <summary>
    /// Allows an Ascended mage to initiate eligible colonists into Foundation status
    /// of any magic discipline (built-in, Weather Mage, or custom) the mentor has Ascended.
    /// Used by RWoM: Arcane Academy's Mentor's Lectern (no item cost or cooldown).
    /// </summary>
    public static class MentorInitiation
    {
        public static List<string> GetAscendedMagicDisciplines(Pawn mentor)
        {
            var result = new List<string>();
            if (!ClassProgressionFeature.Enabled || mentor == null || mentor.Dead || mentor.Downed || mentor.Destroyed)
                return result;
            if (!ClassIdentity.TryGetState(mentor, out var state))
                return result;

            foreach (var d in state.Disciplines)
            {
                if (d == null || d.Stage != InitiationStage.Ascended)
                    continue;
                if ((d.Domain & DisciplineDomain.Magic) == 0)
                    continue;
                if (string.IsNullOrEmpty(d.ClassId) || result.Contains(d.ClassId))
                    continue;
                if (ResolveBuiltInProfile(d.ClassId) != null || ResolveCustomMagicBaseClass(d.ClassId) != null)
                    result.Add(d.ClassId);
            }
            return result;
        }

        public static string GetDisciplineLabel(string classId)
        {
            if (string.IsNullOrEmpty(classId)) return string.Empty;
            string label = ClassIdentity.DisciplineLabel(classId);
            if (!string.IsNullOrEmpty(label)) return label;
            var cls = ResolveCustomMagicBaseClass(classId);
            if (cls?.classTrait != null)
                return cls.classTrait.DataAtDegree(cls.traitDegree)?.LabelCap ?? cls.classTrait.LabelCap;
            return classId;
        }

        private static ClassDisciplineDef ResolveBuiltInProfile(string classId)
            => ClassInitiation.FoundationProfiles.FirstOrDefault(p => p != null && p.profileId == classId);

        private static TM_CustomClass ResolveCustomMagicBaseClass(string classId)
        {
            if (TM_ClassUtility.CustomClasses == null) return null;
            for (int i = 0; i < TM_ClassUtility.CustomClasses.Count; i++)
            {
                var cls = TM_ClassUtility.CustomClasses[i];
                if (cls == null || !cls.isMage || cls.isAdvancedClass || cls.classTrait == null)
                    continue;
                var profile = CustomClassProgression.ProfileForTrait(cls.classTrait);
                if (profile != null && profile.profileId == classId)
                    return cls;
            }
            return null;
        }

        public static bool CanInitiate(Pawn mentor, Pawn apprentice, string classId)
        {
            if (!ClassProgressionFeature.Enabled || mentor == null || apprentice == null || ReferenceEquals(mentor, apprentice))
                return false;
            if (string.IsNullOrEmpty(classId)) return false;
            if (mentor.Dead || mentor.Downed || mentor.Destroyed || !mentor.Spawned) return false;
            if (apprentice.Dead || apprentice.Downed || apprentice.Destroyed || !apprentice.Spawned) return false;
            if (!apprentice.IsColonistPlayerControlled) return false;
            if (ManaAllergy.HasManaAllergy(apprentice) || ClassInitiation.HasLegacyClass(apprentice)) return false;

            if (!ClassIdentity.TryGetState(mentor, out var mentorState)) return false;
            var mentorPath = mentorState.Find(classId);
            if (mentorPath == null || mentorPath.Stage != InitiationStage.Ascended || (mentorPath.Domain & DisciplineDomain.Magic) == 0)
                return false;

            var builtIn = ResolveBuiltInProfile(classId);
            var custom = builtIn == null ? ResolveCustomMagicBaseClass(classId) : null;
            if (builtIn == null && custom == null) return false;

            if (!ClassIdentity.TryGetState(apprentice, out var appState))
            {
                if (!ClassEnrollment.CanEnrollMage(apprentice)) return false;
                if (builtIn != null)
                {
                    if (builtIn.profileId == "rwom.warlock" && apprentice.gender == Gender.Female) return false;
                    if (builtIn.profileId == "rwom.succubus" && apprentice.gender == Gender.Male) return false;
                    if (builtIn.profileId == "rwom.bard" && apprentice.WorkTagIsDisabled(WorkTags.Social)) return false;
                }
                return true;
            }

            if (appState.Find(classId) != null) return false;
            if (appState.Disciplines.Count >= MulticlassSystem.MaxClassesAllowed) return false;

            return builtIn != null
                ? ClassInitiation.CanGrantMulticlassMagicFoundation(apprentice, builtIn)
                : CustomClassProgression.CanGrantMulticlassCustomBase(apprentice, custom);
        }

        public static bool TryInitiate(Pawn mentor, Pawn apprentice, string classId)
        {
            if (!CanInitiate(mentor, apprentice, classId)) return false;

            var builtIn = ResolveBuiltInProfile(classId);
            var custom = builtIn == null ? ResolveCustomMagicBaseClass(classId) : null;
            if (builtIn == null && custom == null) return false;

            bool enrolledFresh = false;
            if (!ClassIdentity.TryGetState(apprentice, out _))
            {
                if (!ClassEnrollment.TryEnrollMage(apprentice)) return false;
                enrolledFresh = true;
            }

            bool ok = builtIn != null
                ? ClassInitiation.GrantMulticlassMagicFoundation(apprentice, builtIn)
                : CustomClassProgression.GrantMulticlassCustomBase(apprentice, custom);

            if (!ok && enrolledFresh)
            {
                // Leave clean state if the fresh enrollment could not be followed by the discipline grant.
                return false;
            }
            return ok;
        }
    }
}
