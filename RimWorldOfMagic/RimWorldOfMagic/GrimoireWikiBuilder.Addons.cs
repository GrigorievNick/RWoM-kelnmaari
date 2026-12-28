using System.Collections.Generic;
using Verse;

namespace TorannMagic
{
    internal static class GrimoireWikiWeb
    {
        private const string BaseUrl = "https://kelnmaari.github.io/RWoM-Wiki/";

        public static string ActiveLangCode()
        {
            string folder = LanguageDatabase.activeLanguage?.folderName ?? "English";
            return folder switch
            {
                "Russian" => "ru",
                "ChineseSimplified" => "zh",
                "Japanese" => "ja",
                "Portuguese" => "pt",
                "PortugueseBrazilian" => "pt-BR",
                "Spanish" => "es",
                "Turkish" => "tr",
                "Ukrainian" => "uk",
                _ => "en"
            };
        }

        public static string BuildUrl(string route)
        {
            string lang = ActiveLangCode();
            string clean = (route ?? "home").TrimStart('/');
            return $"{BaseUrl}#/{lang}/{clean}";
        }

        public static string ResolveEntryUrl(WikiSection section, WikiEntry entry)
        {
            if (!string.IsNullOrEmpty(entry?.WebRoute))
                return BuildUrl(entry.WebRoute);

            if (section == WikiSection.Addons) return BuildUrl("addons");
            if (section == WikiSection.Bestiary) return BuildUrl("bestiary");
            if (section == WikiSection.Classes) return BuildUrl("page/RWoM/Systems/Class_Progression");
            if (section == WikiSection.Spells || section == WikiSection.Martial) return BuildUrl("page/RWoM/Systems/Mana_and_Stamina");
            if (section == WikiSection.Mechanics && entry?.Id != null)
            {
                string route = entry.Id switch
                {
                    "mech:aether_flow" => "page/RWoM/Systems/Aether_Flow",
                    "mech:aether_engineering" => "page/RWoM/Systems/Aether_Flow",
                    "mech:class_progression" => "page/RWoM/Systems/Class_Progression",
                    "mech:necro_control" => "page/RWoM/Systems/Necromancy_Control",
                    "mech:flesh_development" => "page/RWoM/Systems/Necromancy_Control",
                    "mech:arcane_prosthetics" => "page/RWoM/Systems/Rune_Carving",
                    "mech:arcane_growth_vat" => "page/RWoM/Systems/Rune_Carving",
                    "mech:hardmode_healing" => "page/RWoM/Systems/Mana_and_Stamina",
                    "mech:mana_allergy" => "page/RWoM/Systems/Mana_and_Stamina",
                    "mech:aether_appliances" => "addon/RWOM-Aether-Appliance",
                    "mech:aether_realms" => "addon/RWOM-Aether-Realms",
                    "mech:colony_atlas" => "page/RWoM/Systems/Colony_Atlas",
                    "mech:vfx_and_reactions" => "page/RWoM/Systems/Aether_Flow",
                    "mech:ability_bar" => "page/RWoM/Systems/Class_Progression",
                    "mech:chronicle" => "home",
                    _ => "page/RWoM/Systems/Aether_Flow"
                };
                return BuildUrl(route);
            }
            return BuildUrl("home");
        }

        internal static List<WikiEntry> BuildAddons()
        {
            var specs = new[]
            {
                ("RWOM-Aether-Appliance", "huginn.rwom.aetherappliances", "TM_AA_Smithy",
                    "TM_WikiAddon_Appliance_Title", "TM_WikiAddon_Appliance_Body", "TM_WikiAddon_Appliance_Details"),
                ("RWOM-Aether-Bastion", "huginn.rwom.aetherbastion", "TM_AB_BarrierPylon",
                    "TM_WikiAddon_Bastion_Title", "TM_WikiAddon_Bastion_Body", "TM_WikiAddon_Bastion_Details"),
                ("RWOM-Aether-Crystalloid", "huginn.rwom.aethericcrystalloid", "TM_AC_CrysteelRefinery",
                    "TM_WikiAddon_Crystalloid_Title", "TM_WikiAddon_Crystalloid_Body", "TM_WikiAddon_Crystalloid_Details"),
                ("RWOM-Aether-Ecology", "huginn.rwom.aetherecology", "TM_AE_ResonancePlanter",
                    "TM_WikiAddon_Ecology_Title", "TM_WikiAddon_Ecology_Body", "TM_WikiAddon_Ecology_Details"),
                ("RWOM-Aether-Medicine", "huginn.rwom.aethermedicine", "TM_AM_StabilizationPod",
                    "TM_WikiAddon_Medicine_Title", "TM_WikiAddon_Medicine_Body", "TM_WikiAddon_Medicine_Details"),
                ("RWOM-Aether-Realms", "huginn.rwom.aetherrealms", "TM_AR_RiftGate",
                    "TM_WikiAddon_Realms_Title", "TM_WikiAddon_Realms_Body", "TM_WikiAddon_Realms_Details"),
                ("RWOM-Aether-Relics", "huginn.rwom.aetherrelics", "TM_AR_ReliquaryBench",
                    "TM_WikiAddon_Relics_Title", "TM_WikiAddon_Relics_Body", "TM_WikiAddon_Relics_Details"),
                ("RWOM-Aether-Trade", "huginn.rwom.aethertrade", "TM_AT_ContractBoard",
                    "TM_WikiAddon_Trade_Title", "TM_WikiAddon_Trade_Body", "TM_WikiAddon_Trade_Details"),
                ("RWOM-Aether-Voyages", "huginn.rwom.aethervoyages", "TM_AV_AstralDirectionFinder",
                    "TM_WikiAddon_Voyages_Title", "TM_WikiAddon_Voyages_Body", "TM_WikiAddon_Voyages_Details"),
                ("RWOM-Aetheric-Bestiary", "huginn.rwom.aethericbestiary", "TM_AB_BestiaryStand",
                    "TM_WikiAddon_Bestiary_Title", "TM_WikiAddon_Bestiary_Body", "TM_WikiAddon_Bestiary_Details"),
                ("RWOM-Arcane-Academy", "huginn.rwom.arcaneacademy", "TM_AAc_MentorLectern",
                    "TM_WikiAddon_Academy_Title", "TM_WikiAddon_Academy_Body", "TM_WikiAddon_Academy_Details"),
                ("RWOM-Elemental-Aether", "huginn.rwom.elementalaether", "TM_EA_LightningRod",
                    "TM_WikiAddon_Elemental_Title", "TM_WikiAddon_Elemental_Body", "TM_WikiAddon_Elemental_Details"),
                ("RWOM-Metamagic", "huginn.rwom.metamagic", "TM_MM_AltarOfAspects",
                    "TM_WikiAddon_Metamagic_Title", "TM_WikiAddon_Metamagic_Body", "TM_WikiAddon_Metamagic_Details"),
                ("RWOM-Race-Support", "huginn.rwom.racesupport", "TM_Grimoire",
                    "TM_WikiAddon_RaceSupport_Title", "TM_WikiAddon_RaceSupport_Body", "TM_WikiAddon_RaceSupport_Details"),
            };

            var list = new List<WikiEntry>(specs.Length);
            string installedLbl = "TM_WikiAddon_Installed".Translate().ToString();
            string notInstalledLbl = "TM_WikiAddon_NotInstalled".Translate().ToString();
            string detailsHdr = "TM_WikiSection_Formulas".Translate().ToString();

            foreach (var (id, pkg, iconDef, titleKey, bodyKey, detailsKey) in specs)
            {
                bool active = ModsConfig.IsActive(pkg);
                var icon = DefDatabase<ThingDef>.GetNamedSilentFail(iconDef)
                    ?? DefDatabase<ThingDef>.GetNamedSilentFail("TM_Grimoire");
                var entry = new WikiEntry(titleKey.Translate().ToString(), bodyKey.Translate().ToString(), icon)
                {
                    Id = "addon:" + id,
                    Subtitle = (active ? "✓ " + installedLbl : "○ " + notInstalledLbl) + " · " + pkg,
                    Category = active ? "Installed" : "NotInstalled",
                    LearnedByPawn = active,
                    WebRoute = "addon/" + id,
                    Tags = new List<string> { active ? "Installed" : "NotInstalled" },
                    CollapsibleSections = new List<WikiCollapsibleSection>
                    {
                        new WikiCollapsibleSection(id + ":details", detailsHdr, detailsKey.Translate().ToString(), defaultCollapsed: false)
                    }
                };
                list.Add(entry);
            }
            return list;
        }
    }
}
