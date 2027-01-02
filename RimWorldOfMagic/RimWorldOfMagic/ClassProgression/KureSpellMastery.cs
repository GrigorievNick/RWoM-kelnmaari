using S = TorannMagic.ClassProgression.SpellMastery;
using B = TorannMagic.ClassProgression.SpellMastery.MasteryBranch;
using D = TorannMagic.ClassProgression.DisciplineDomain;

namespace TorannMagic.ClassProgression
{
    /// <summary>
    /// Handcrafted 3-branch mastery specializations for Kure's AROM custom classes (Number >= 10001).
    /// Kept separate from <see cref="SpellMastery.Choices"/> (1..990) so RWoM core numbering and saves
    /// never shift when Kure is absent or updated. Every choice executes real C# effects via
    /// <see cref="AetherFlow.AetherClassSynergy"/>, <see cref="CompAbilityUserMagic.ActualManaCost"/>,
    /// <see cref="CompAbilityUserMight.ActualStaminaCost"/>, <see cref="MagicAbility"/> /
    /// <see cref="MightAbility"/> cooldown multipliers, and the Kure explosion-radius patch.
    /// Aether slots: 0=Necrotic, 1=WildSurge, 2=AnimaGrace, 3=VoidHaze.
    /// </summary>
    internal static class KureSpellMastery
    {
        internal const int BaseNumber = 10001;

        internal static readonly S.Choice[] Choices =
        {
            // === Kure Magic M1 (1..68 = 204 choices: 10001..10204) ===
            new(10001, "k_mpossess_deep", "rwom.tm_masspossess", null, null, "TM_MassPossess", manaRefundPct: 0.15f, isUniversal: true, branch: B.Classic),
            new(10002, "k_mpossess_swift", "rwom.tm_masspossess", null, null, "TM_MassPossess", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10003, "k_mpossess_void", "rwom.tm_masspossess", null, null, "TM_MassPossess", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(10004, "k_imbuee_gen", "rwom.tm_imbueenergy", null, null, "TM_ImbueEnergy", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10005, "k_imbuee_swift", "rwom.tm_imbueenergy", null, null, "TM_ImbueEnergy", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10006, "k_imbuee_ley", "rwom.tm_imbueenergy", null, null, "TM_ImbueEnergy", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, leyThreshold: 0.60f, leyManaRefundPct: 0.25f),

            new(10007, "k_bark_firm", "rwom.tm_barkskin", null, null, "TM_Barkskin", manaRefundPct: 0.18f, isUniversal: true, branch: B.Classic),
            new(10008, "k_bark_swift", "rwom.tm_barkskin", null, null, "TM_Barkskin", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10009, "k_bark_anima", "rwom.tm_barkskin", null, null, "TM_Barkskin", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10010, "k_mnat_wide", "rwom.tm_miracleofnature", null, null, "TM_MiracleOfNature", radiusFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10011, "k_mnat_swift", "rwom.tm_miracleofnature", null, null, "TM_MiracleOfNature", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10012, "k_mnat_anima", "rwom.tm_miracleofnature", null, null, "TM_MiracleOfNature", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 1.00f, aetherBurstStrength: 0.82f),

            new(10013, "k_infur_deep", "rwom.tm_infuriate", null, null, "TM_Infuriate", manaRefundPct: 0.18f, isUniversal: true, branch: B.Classic),
            new(10014, "k_infur_swift", "rwom.tm_infuriate", null, null, "TM_Infuriate", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10015, "k_infur_void", "rwom.tm_infuriate", null, null, "TM_Infuriate", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10016, "k_bramble_wide", "rwom.tm_bramblepatch", null, null, "TM_BramblePatch", damageFactor: 1.25f, radiusFactor: 1.20f, isUniversal: true, branch: B.Classic),
            new(10017, "k_bramble_swift", "rwom.tm_bramblepatch", null, null, "TM_BramblePatch", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10018, "k_bramble_anima", "rwom.tm_bramblepatch", null, null, "TM_BramblePatch", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10019, "k_awall_firm", "rwom.tm_arcanewall", null, null, "TM_ArcaneWall", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10020, "k_awall_swift", "rwom.tm_arcanewall", null, null, "TM_ArcaneWall", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10021, "k_awall_ley", "rwom.tm_arcanewall", null, null, "TM_ArcaneWall", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.64f, leyThreshold: 0.60f, leyManaRefundPct: 0.25f),

            new(10022, "k_clrmind_lucid", "rwom.tm_clearmind", null, null, "TM_ClearMind", manaRefundPct: 0.30f, isUniversal: true, branch: B.Classic),
            new(10023, "k_clrmind_swift", "rwom.tm_clearmind", null, null, "TM_ClearMind", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10024, "k_clrmind_ley", "rwom.tm_clearmind", null, null, "TM_ClearMind", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true, leyThreshold: 0.55f, leyManaRefundPct: 0.30f),

            new(10025, "k_twind_surge", "rwom.tm_tailwind", null, null, "TM_Tailwind", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10026, "k_twind_swift", "rwom.tm_tailwind", null, null, "TM_Tailwind", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10027, "k_twind_gale", "rwom.tm_tailwind", null, null, "TM_Tailwind", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10028, "k_gfinale_grand", "rwom.tm_grandfinale", null, null, "TM_GrandFinale", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10029, "k_gfinale_swift", "rwom.tm_grandfinale", null, null, "TM_GrandFinale", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10030, "k_gfinale_anima", "rwom.tm_grandfinale", null, null, "TM_GrandFinale", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(10031, "k_diffract_veil", "rwom.tm_diffraction", null, null, "TM_Diffraction", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10032, "k_diffract_swift", "rwom.tm_diffraction", null, null, "TM_Diffraction", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10033, "k_diffract_void", "rwom.tm_diffraction", null, null, "TM_Diffraction", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10034, "k_shadsong_hush", "rwom.tm_shadowsong", null, null, "TM_Shadowsong", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10035, "k_shadsong_swift", "rwom.tm_shadowsong", null, null, "TM_Shadowsong", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10036, "k_shadsong_void", "rwom.tm_shadowsong", null, null, "TM_Shadowsong", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(10037, "k_sclone_echo", "rwom.tm_shadowclone", null, null, "TM_ShadowClone", manaRefundPct: 0.18f, isUniversal: true, branch: B.Classic),
            new(10038, "k_sclone_swift", "rwom.tm_shadowclone", null, null, "TM_ShadowClone", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10039, "k_sclone_void", "rwom.tm_shadowclone", null, null, "TM_ShadowClone", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10040, "k_sshur_keen", "rwom.tm_shadowshuriken", null, null, "TM_ShadowShuriken", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10041, "k_sshur_swift", "rwom.tm_shadowshuriken", null, null, "TM_ShadowShuriken", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10042, "k_sshur_void", "rwom.tm_shadowshuriken", null, null, "TM_ShadowShuriken", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10043, "k_hyoton_frost", "rwom.tm_hyoton", null, null, "TM_Hyoton", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10044, "k_hyoton_swift", "rwom.tm_hyoton", null, null, "TM_Hyoton", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10045, "k_hyoton_anima", "rwom.tm_hyoton", null, null, "TM_Hyoton", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10046, "k_katon_scorch", "rwom.tm_katon", null, null, "TM_Katon", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10047, "k_katon_wide", "rwom.tm_katon", null, null, "TM_Katon", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10048, "k_katon_wild", "rwom.tm_katon", null, null, "TM_Katon", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10049, "k_ketsueki_blast", "rwom.tm_ketsuekiton", null, null, "TM_Ketsuekiton", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10050, "k_ketsueki_swift", "rwom.tm_ketsuekiton", null, null, "TM_Ketsuekiton", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10051, "k_ketsueki_miasma", "rwom.tm_ketsuekiton", null, null, "TM_Ketsuekiton", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10052, "k_dispel_clean", "rwom.tm_dispel", null, null, "TM_Dispel", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10053, "k_dispel_swift", "rwom.tm_dispel", null, null, "TM_Dispel", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10054, "k_dispel_ley", "rwom.tm_dispel", null, null, "TM_Dispel", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherConsume: 0.15f),

            new(10055, "k_fheal_potent", "rwom.tm_fastheal", null, null, "TM_FastHeal", manaRefundPct: 0.18f, isUniversal: true, branch: B.Classic),
            new(10056, "k_fheal_swift", "rwom.tm_fastheal", null, null, "TM_FastHeal", manaCostFactor: 0.78f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10057, "k_fheal_anima", "rwom.tm_fastheal", null, null, "TM_FastHeal", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10058, "k_protect_ward", "rwom.tm_protect", null, null, "TM_Protect", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10059, "k_protect_swift", "rwom.tm_protect", null, null, "TM_Protect", manaCostFactor: 0.78f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10060, "k_protect_anima", "rwom.tm_protect", null, null, "TM_Protect", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.64f),

            new(10061, "k_sap_pierce", "rwom.tm_sap", null, null, "TM_Sap", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10062, "k_sap_swift", "rwom.tm_sap", null, null, "TM_Sap", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10063, "k_sap_void", "rwom.tm_sap", null, null, "TM_Sap", damageFactor: 1.10f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.62f),

            new(10064, "k_lumen_beam", "rwom.tm_lumenshot", null, null, "TM_LumenShot", damageFactor: 1.25f, radiusFactor: 1.20f, isUniversal: true, branch: B.Classic),
            new(10065, "k_lumen_swift", "rwom.tm_lumenshot", null, null, "TM_LumenShot", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10066, "k_lumen_anima", "rwom.tm_lumenshot", null, null, "TM_LumenShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10067, "k_mshock_deep", "rwom.tm_mindshock", null, null, "TM_MindShock", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10068, "k_mshock_swift", "rwom.tm_mindshock", null, null, "TM_MindShock", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10069, "k_mshock_void", "rwom.tm_mindshock", null, null, "TM_MindShock", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10070, "k_gdispel_pure", "rwom.tm_greaterdispel", null, null, "TM_GreaterDispel", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10071, "k_gdispel_swift", "rwom.tm_greaterdispel", null, null, "TM_GreaterDispel", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10072, "k_gdispel_ley", "rwom.tm_greaterdispel", null, null, "TM_GreaterDispel", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherConsume: 0.15f),

            new(10073, "k_nzone_deep", "rwom.tm_nullzone", null, null, "TM_NullZone", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10074, "k_nzone_swift", "rwom.tm_nullzone", null, null, "TM_NullZone", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10075, "k_nzone_void", "rwom.tm_nullzone", null, null, "TM_NullZone", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(10076, "k_dflight_light", "rwom.tm_darkflight", null, null, "TM_DarkFlight", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10077, "k_dflight_swift", "rwom.tm_darkflight", null, null, "TM_DarkFlight", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10078, "k_dflight_void", "rwom.tm_darkflight", null, null, "TM_DarkFlight", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.64f, aetherAtCaster: true),

            new(10079, "k_aflight_light", "rwom.tm_advancedflight", null, null, "TM_AdvancedFlight", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10080, "k_aflight_swift", "rwom.tm_advancedflight", null, null, "TM_AdvancedFlight", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10081, "k_aflight_gale", "rwom.tm_advancedflight", null, null, "TM_AdvancedFlight", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.64f, aetherAtCaster: true),

            new(10082, "k_stifle_choke", "rwom.tm_stifle", null, null, "TM_Stifle", manaRefundPct: 0.18f, isUniversal: true, branch: B.Classic),
            new(10083, "k_stifle_swift", "rwom.tm_stifle", null, null, "TM_Stifle", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10084, "k_stifle_void", "rwom.tm_stifle", null, null, "TM_Stifle", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10085, "k_updraft_pull", "rwom.tm_updraftb", null, null, "TM_UpdraftB", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10086, "k_updraft_swift", "rwom.tm_updraftb", null, null, "TM_UpdraftB", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10087, "k_updraft_gale", "rwom.tm_updraftb", null, null, "TM_UpdraftB", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.64f),

            new(10088, "k_wstep_surge", "rwom.tm_windstep", null, null, "TM_Windstep", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10089, "k_wstep_swift", "rwom.tm_windstep", null, null, "TM_Windstep", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10090, "k_wstep_gale", "rwom.tm_windstep", null, null, "TM_Windstep", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10091, "k_gust_blast", "rwom.tm_gust", null, null, "TM_Gust", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10092, "k_gust_swift", "rwom.tm_gust", null, null, "TM_Gust", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10093, "k_gust_gale", "rwom.tm_gust", null, null, "TM_Gust", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10094, "k_feyw_calm", "rwom.tm_feywinds", null, null, "TM_FeyWinds", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10095, "k_feyw_swift", "rwom.tm_feywinds", null, null, "TM_FeyWinds", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10096, "k_feyw_gale", "rwom.tm_feywinds", null, null, "TM_FeyWinds", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(10097, "k_feywl_calm", "rwom.tm_feywindslearnable", null, null, "TM_FeyWindsLearnable", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10098, "k_feywl_swift", "rwom.tm_feywindslearnable", null, null, "TM_FeyWindsLearnable", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10099, "k_feywl_gale", "rwom.tm_feywindslearnable", null, null, "TM_FeyWindsLearnable", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10100, "k_gale_tempest", "rwom.tm_gale", null, null, "TM_Gale", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10101, "k_gale_swift", "rwom.tm_gale", null, null, "TM_Gale", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10102, "k_gale_wild", "rwom.tm_gale", null, null, "TM_Gale", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(10103, "k_pbile_vile", "rwom.tm_putridbile", null, null, "TM_PutridBile", manaRefundPct: 0.18f, isUniversal: true, branch: B.Classic),
            new(10104, "k_pbile_swift", "rwom.tm_putridbile", null, null, "TM_PutridBile", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10105, "k_pbile_miasma", "rwom.tm_putridbile", null, null, "TM_PutridBile", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10106, "k_sfetter_bind", "rwom.tm_shadowfetters", null, null, "TM_ShadowFetters", manaRefundPct: 0.18f, isUniversal: true, branch: B.Classic),
            new(10107, "k_sfetter_swift", "rwom.tm_shadowfetters", null, null, "TM_ShadowFetters", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10108, "k_sfetter_void", "rwom.tm_shadowfetters", null, null, "TM_ShadowFetters", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10109, "k_paranoia_dread", "rwom.tm_paranoia", null, null, "TM_Paranoia", manaRefundPct: 0.18f, isUniversal: true, branch: B.Classic),
            new(10110, "k_paranoia_swift", "rwom.tm_paranoia", null, null, "TM_Paranoia", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10111, "k_paranoia_void", "rwom.tm_paranoia", null, null, "TM_Paranoia", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10112, "k_bcurse_bleed", "rwom.tm_bloodcurse", null, null, "TM_BloodCurse", manaRefundPct: 0.18f, isUniversal: true, branch: B.Classic),
            new(10113, "k_bcurse_swift", "rwom.tm_bloodcurse", null, null, "TM_BloodCurse", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10114, "k_bcurse_miasma", "rwom.tm_bloodcurse", null, null, "TM_BloodCurse", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10115, "k_rsoul_doom", "rwom.tm_rendsoul", null, null, "TM_RendSoul", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10116, "k_rsoul_swift", "rwom.tm_rendsoul", null, null, "TM_RendSoul", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10117, "k_rsoul_miasma", "rwom.tm_rendsoul", null, null, "TM_RendSoul", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(10118, "k_wail_shriek", "rwom.tm_wailofdoom", null, null, "TM_WailOfDoom", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10119, "k_wail_swift", "rwom.tm_wailofdoom", null, null, "TM_WailOfDoom", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10120, "k_wail_miasma", "rwom.tm_wailofdoom", null, null, "TM_WailOfDoom", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.90f, aetherBurstStrength: 0.82f),

            new(10121, "k_zdev_fury", "rwom.tm_zealousdevotion", null, null, "TM_ZealousDevotion", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10122, "k_zdev_calm", "rwom.tm_zealousdevotion", null, null, "TM_ZealousDevotion", manaRefundFlat: 0.05f, isUniversal: true, branch: B.Tactical),
            new(10123, "k_zdev_anima", "rwom.tm_zealousdevotion", null, null, "TM_ZealousDevotion", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.74f, aetherAtCaster: true),

            new(10124, "k_bfaith_firm", "rwom.tm_blindfaith", null, null, "TM_BlindFaith", manaRefundFlat: 0.05f, isUniversal: true, branch: B.Classic),
            new(10125, "k_bfaith_swift", "rwom.tm_blindfaith", null, null, "TM_BlindFaith", cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10126, "k_bfaith_anima", "rwom.tm_blindfaith", null, null, "TM_BlindFaith", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10127, "k_tbolt_arc", "rwom.tm_thunderbolt", null, null, "TM_Thunderbolt", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10128, "k_tbolt_swift", "rwom.tm_thunderbolt", null, null, "TM_Thunderbolt", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10129, "k_tbolt_wild", "rwom.tm_thunderbolt", null, null, "TM_Thunderbolt", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10130, "k_mmine_prime", "rwom.tm_manamine", null, null, "TM_ManaMine", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10131, "k_mmine_swift", "rwom.tm_manamine", null, null, "TM_ManaMine", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10132, "k_mmine_wild", "rwom.tm_manamine", null, null, "TM_ManaMine", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10133, "k_oshield_fort", "rwom.tm_omnishield", null, null, "TM_OmniShield", manaRefundFlat: 0.06f, isUniversal: true, branch: B.Classic),
            new(10134, "k_oshield_wide", "rwom.tm_omnishield", null, null, "TM_OmniShield", radiusFactor: 1.25f, isUniversal: true, branch: B.Tactical),
            new(10135, "k_oshield_anima", "rwom.tm_omnishield", null, null, "TM_OmniShield", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.74f),

            new(10136, "k_chantam_calm", "rwom.tm_chantofarchmage", null, null, "TM_ChantOfArchmage", manaRefundFlat: 0.06f, isUniversal: true, branch: B.Classic),
            new(10137, "k_chantam_ley", "rwom.tm_chantofarchmage", null, null, "TM_ChantOfArchmage", isUniversal: true, branch: B.Tactical, cooldownFactor: 0.78f, manaRefundFlat: 0.04f, aetherConsume: 0.10f),
            new(10138, "k_chantam_anima", "rwom.tm_chantofarchmage", null, null, "TM_ChantOfArchmage", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(10139, "k_vtrav_light", "rwom.tm_verdanttraversal", null, null, "TM_VerdantTraversal", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10140, "k_vtrav_swift", "rwom.tm_verdanttraversal", null, null, "TM_VerdantTraversal", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10141, "k_vtrav_anima", "rwom.tm_verdanttraversal", null, null, "TM_VerdantTraversal", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(10142, "k_vtravb_light", "rwom.tm_verdanttraversalb", null, null, "TM_VerdantTraversalB", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10143, "k_vtravb_swift", "rwom.tm_verdanttraversalb", null, null, "TM_VerdantTraversalB", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10144, "k_vtravb_anima", "rwom.tm_verdanttraversalb", null, null, "TM_VerdantTraversalB", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(10145, "k_eorig_frugal", "rwom.tm_elementalorigin", null, null, "TM_ElementalOrigin", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10146, "k_eorig_swift", "rwom.tm_elementalorigin", null, null, "TM_ElementalOrigin", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10147, "k_eorig_wild", "rwom.tm_elementalorigin", null, null, "TM_ElementalOrigin", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(10148, "k_hberry_bloom", "rwom.tm_healberry", null, null, "TM_Healberry", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10149, "k_hberry_swift", "rwom.tm_healberry", null, null, "TM_Healberry", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10150, "k_hberry_anima", "rwom.tm_healberry", null, null, "TM_Healberry", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10151, "k_htrap_lure", "rwom.tm_honeytrap", null, null, "TM_Honeytrap", radiusFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10152, "k_htrap_swift", "rwom.tm_honeytrap", null, null, "TM_Honeytrap", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10153, "k_htrap_anima", "rwom.tm_honeytrap", null, null, "TM_Honeytrap", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10154, "k_suncall_wide", "rwom.tm_suncall", null, null, "TM_Suncall", radiusFactor: 1.20f, isUniversal: true, branch: B.Classic),
            new(10155, "k_suncall_swift", "rwom.tm_suncall", null, null, "TM_Suncall", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10156, "k_suncall_anima", "rwom.tm_suncall", null, null, "TM_Suncall", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(10157, "k_bsoak_rich", "rwom.tm_bloodsoak", null, null, "TM_Bloodsoak", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10158, "k_bsoak_swift", "rwom.tm_bloodsoak", null, null, "TM_Bloodsoak", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10159, "k_bsoak_miasma", "rwom.tm_bloodsoak", null, null, "TM_Bloodsoak", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10160, "k_combust_blast", "rwom.tm_combust", null, null, "TM_Combust", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10161, "k_combust_wide", "rwom.tm_combust", null, null, "TM_Combust", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10162, "k_combust_wild", "rwom.tm_combust", null, null, "TM_Combust", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(10163, "k_tprac_frugal", "rwom.tm_targetpractice", null, null, "TM_TargetPractice", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10164, "k_tprac_swift", "rwom.tm_targetpractice", null, null, "TM_TargetPractice", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10165, "k_tprac_wild", "rwom.tm_targetpractice", null, null, "TM_TargetPractice", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.90f, aetherBurstStrength: 0.80f),

            new(10166, "k_sgaze_dread", "rwom.tm_stalkersgaze", null, null, "TM_StalkersGaze", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10167, "k_sgaze_swift", "rwom.tm_stalkersgaze", null, null, "TM_StalkersGaze", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10168, "k_sgaze_void", "rwom.tm_stalkersgaze", null, null, "TM_StalkersGaze", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10169, "k_echan_prime", "rwom.tm_energychanneling", null, null, "TM_EnergyChanneling", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10170, "k_echan_swift", "rwom.tm_energychanneling", null, null, "TM_EnergyChanneling", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10171, "k_echan_ley", "rwom.tm_energychanneling", null, null, "TM_EnergyChanneling", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f, aetherConsume: 0.15f),

            new(10172, "k_ghands_deft", "rwom.tm_guidedhands", null, null, "TM_GuidedHands", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10173, "k_ghands_swift", "rwom.tm_guidedhands", null, null, "TM_GuidedHands", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10174, "k_ghands_anima", "rwom.tm_guidedhands", null, null, "TM_GuidedHands", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.64f),

            new(10175, "k_csup_frugal", "rwom.tm_createsupplies", null, null, "TM_CreateSupplies", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10176, "k_csup_swift", "rwom.tm_createsupplies", null, null, "TM_CreateSupplies", manaCostFactor: 0.80f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10177, "k_csup_ley", "rwom.tm_createsupplies", null, null, "TM_CreateSupplies", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f, aetherAtCaster: true, leyThreshold: 0.60f, leyManaRefundPct: 0.25f),

            new(10178, "k_cwall_frugal", "rwom.tm_createwall", null, null, "TM_CreateWall", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10179, "k_cwall_swift", "rwom.tm_createwall", null, null, "TM_CreateWall", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10180, "k_cwall_ley", "rwom.tm_createwall", null, null, "TM_CreateWall", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.40f, aetherBurstStrength: 0.58f),

            new(10181, "k_cdoor_frugal", "rwom.tm_createdoor", null, null, "TM_CreateDoor", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10182, "k_cdoor_swift", "rwom.tm_createdoor", null, null, "TM_CreateDoor", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10183, "k_cdoor_ley", "rwom.tm_createdoor", null, null, "TM_CreateDoor", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.40f, aetherBurstStrength: 0.58f),

            new(10184, "k_clight_frugal", "rwom.tm_createlight", null, null, "TM_CreateLight", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10185, "k_clight_swift", "rwom.tm_createlight", null, null, "TM_CreateLight", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10186, "k_clight_anima", "rwom.tm_createlight", null, null, "TM_CreateLight", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10187, "k_demo_heavy", "rwom.tm_demolish", null, null, "TM_Demolish", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10188, "k_demo_wide", "rwom.tm_demolish", null, null, "TM_Demolish", radiusFactor: 1.30f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10189, "k_demo_wild", "rwom.tm_demolish", null, null, "TM_Demolish", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10190, "k_cmine_prime", "rwom.tm_createmine", null, null, "TM_CreateMine", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10191, "k_cmine_swift", "rwom.tm_createmine", null, null, "TM_CreateMine", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10192, "k_cmine_wild", "rwom.tm_createmine", null, null, "TM_CreateMine", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10193, "k_cturret_prime", "rwom.tm_createturret", null, null, "TM_CreateTurret", manaRefundPct: 0.18f, isUniversal: true, branch: B.Classic),
            new(10194, "k_cturret_swift", "rwom.tm_createturret", null, null, "TM_CreateTurret", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10195, "k_cturret_ley", "rwom.tm_createturret", null, null, "TM_CreateTurret", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10196, "k_rvines_sharp", "rwom.tm_rendingvines", null, null, "TM_RendingVines", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10197, "k_rvines_wide", "rwom.tm_rendingvines", null, null, "TM_RendingVines", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10198, "k_rvines_wild", "rwom.tm_rendingvines", null, null, "TM_RendingVines", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10199, "k_enflame_scorch", "rwom.tm_enflame", null, null, "TM_Enflame", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10200, "k_enflame_wide", "rwom.tm_enflame", null, null, "TM_Enflame", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10201, "k_enflame_wild", "rwom.tm_enflame", null, null, "TM_Enflame", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10202, "k_wdrop_heavy", "rwom.tm_walldrop", null, null, "TM_WallDrop", damageFactor: 1.25f, radiusFactor: 1.15f, isUniversal: true, branch: B.Classic),
            new(10203, "k_wdrop_swift", "rwom.tm_walldrop", null, null, "TM_WallDrop", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10204, "k_wdrop_ley", "rwom.tm_walldrop", null, null, "TM_WallDrop", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            // === Kure Magic M2 (69..138 = 210 choices: 10205..10414) ===
            new(10205, "k_destab_deep", "rwom.tm_destabilize", null, null, "TM_Destabilize", manaRefundPct: 0.18f, isUniversal: true, branch: B.Classic),
            new(10206, "k_destab_swift", "rwom.tm_destabilize", null, null, "TM_Destabilize", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10207, "k_destab_void", "rwom.tm_destabilize", null, null, "TM_Destabilize", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10208, "k_fort_wide", "rwom.tm_fortify", null, null, "TM_Fortify", radiusFactor: 1.20f, isUniversal: true, branch: B.Classic),
            new(10209, "k_fort_swift", "rwom.tm_fortify", null, null, "TM_Fortify", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10210, "k_fort_anima", "rwom.tm_fortify", null, null, "TM_Fortify", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10211, "k_aminef_wide", "rwom.tm_arcaneminefield", null, null, "TM_ArcaneMinefield", radiusFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10212, "k_aminef_swift", "rwom.tm_arcaneminefield", null, null, "TM_ArcaneMinefield", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10213, "k_aminef_wild", "rwom.tm_arcaneminefield", null, null, "TM_ArcaneMinefield", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10214, "k_erift_frugal", "rwom.tm_elementalrift", null, null, "TM_ElementalRift", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10215, "k_erift_swift", "rwom.tm_elementalrift", null, null, "TM_ElementalRift", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10216, "k_erift_wild", "rwom.tm_elementalrift", null, null, "TM_ElementalRift", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 1.00f, aetherBurstStrength: 0.85f),

            new(10217, "k_ecchan_frugal", "rwom.tm_essencechanneling", null, null, "TM_EssenceChanneling", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10218, "k_ecchan_swift", "rwom.tm_essencechanneling", null, null, "TM_EssenceChanneling", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10219, "k_ecchan_ley", "rwom.tm_essencechanneling", null, null, "TM_EssenceChanneling", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f, leyThreshold: 0.60f, leyManaRefundPct: 0.22f),

            new(10220, "k_aschan_frugal", "rwom.tm_aspectchanneling", null, null, "TM_AspectChanneling", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10221, "k_aschan_swift", "rwom.tm_aspectchanneling", null, null, "TM_AspectChanneling", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10222, "k_aschan_wild", "rwom.tm_aspectchanneling", null, null, "TM_AspectChanneling", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10223, "k_lshow_frugal", "rwom.tm_lightshow", null, null, "TM_Lightshow", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10224, "k_lshow_swift", "rwom.tm_lightshow", null, null, "TM_Lightshow", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10225, "k_lshow_wild", "rwom.tm_lightshow", null, null, "TM_Lightshow", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(10226, "k_ptrick_frugal", "rwom.tm_partytrick", null, null, "TM_PartyTrick", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10227, "k_ptrick_swift", "rwom.tm_partytrick", null, null, "TM_PartyTrick", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10228, "k_ptrick_void", "rwom.tm_partytrick", null, null, "TM_PartyTrick", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10229, "k_owchant_frugal", "rwom.tm_oldwiveschant", null, null, "TM_OldWivesChant", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10230, "k_owchant_swift", "rwom.tm_oldwiveschant", null, null, "TM_OldWivesChant", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10231, "k_owchant_anima", "rwom.tm_oldwiveschant", null, null, "TM_OldWivesChant", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10232, "k_llfb_spark", "rwom.tm_lesserlesserfirebolt", null, null, "TM_LesserLesserFirebolt", damageFactor: 1.40f, isUniversal: true, branch: B.Classic),
            new(10233, "k_llfb_swift", "rwom.tm_lesserlesserfirebolt", null, null, "TM_LesserLesserFirebolt", manaCostFactor: 0.70f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10234, "k_llfb_wild", "rwom.tm_lesserlesserfirebolt", null, null, "TM_LesserLesserFirebolt", damageFactor: 1.15f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.62f),

            new(10235, "k_whiteout_chill", "rwom.tm_whiteout", null, null, "TM_Whiteout", manaRefundFlat: 0.04f, isUniversal: true, branch: B.Classic),
            new(10236, "k_whiteout_swift", "rwom.tm_whiteout", null, null, "TM_Whiteout", cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10237, "k_whiteout_void", "rwom.tm_whiteout", null, null, "TM_Whiteout", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10238, "k_sshock_zap", "rwom.tm_staticshock", null, null, "TM_StaticShock", damageFactor: 1.50f, isUniversal: true, branch: B.Classic),
            new(10239, "k_sshock_swift", "rwom.tm_staticshock", null, null, "TM_StaticShock", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10240, "k_sshock_wild", "rwom.tm_staticshock", null, null, "TM_StaticShock", damageFactor: 1.20f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10241, "k_ddream_lucid", "rwom.tm_daydream", null, null, "TM_Daydream", manaRefundFlat: 0.05f, isUniversal: true, branch: B.Classic),
            new(10242, "k_ddream_swift", "rwom.tm_daydream", null, null, "TM_Daydream", cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10243, "k_ddream_ley", "rwom.tm_daydream", null, null, "TM_Daydream", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f, aetherAtCaster: true, manaRefundFlat: 0.03f),

            new(10244, "k_mdrain_deep", "rwom.tm_manadrain", null, null, "TM_ManaDrain", manaRefundPct: 0.30f, isUniversal: true, branch: B.Classic),
            new(10245, "k_mdrain_swift", "rwom.tm_manadrain", null, null, "TM_ManaDrain", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10246, "k_mdrain_void", "rwom.tm_manadrain", null, null, "TM_ManaDrain", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10247, "k_atouch_siphon", "rwom.tm_atronachstouch", null, null, "TM_AtronachsTouch", manaRefundFlat: 0.06f, isUniversal: true, branch: B.Classic),
            new(10248, "k_atouch_swift", "rwom.tm_atronachstouch", null, null, "TM_AtronachsTouch", cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10249, "k_atouch_void", "rwom.tm_atronachstouch", null, null, "TM_AtronachsTouch", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10250, "k_gritual_harvest", "rwom.tm_grimritual", null, null, "TM_GrimRitual", manaRefundFlat: 0.08f, isUniversal: true, branch: B.Classic),
            new(10251, "k_gritual_swift", "rwom.tm_grimritual", null, null, "TM_GrimRitual", cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10252, "k_gritual_necro", "rwom.tm_grimritual", null, null, "TM_GrimRitual", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10253, "k_ovmana_blast", "rwom.tm_overloadmana", null, null, "TM_OverloadMana", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10254, "k_ovmana_wide", "rwom.tm_overloadmana", null, null, "TM_OverloadMana", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10255, "k_ovmana_wild", "rwom.tm_overloadmana", null, null, "TM_OverloadMana", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(10256, "k_cotro_deep", "rwom.tm_curseoftheatro", null, null, "TM_CurseOfTheAtronach", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10257, "k_cotro_swift", "rwom.tm_curseoftheatro", null, null, "TM_CurseOfTheAtronach", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10258, "k_cotro_void", "rwom.tm_curseoftheatro", null, null, "TM_CurseOfTheAtronach", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10259, "k_cleanse_pure", "rwom.tm_cleanse", null, null, "TM_Cleanse", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10260, "k_cleanse_swift", "rwom.tm_cleanse", null, null, "TM_Cleanse", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10261, "k_cleanse_anima", "rwom.tm_cleanse", null, null, "TM_Cleanse", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10262, "k_ashstep_frugal", "rwom.tm_atronachsshadowstep", null, null, "TM_AtronachsShadowstep", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10263, "k_ashstep_swift", "rwom.tm_atronachsshadowstep", null, null, "TM_AtronachsShadowstep", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10264, "k_ashstep_void", "rwom.tm_atronachsshadowstep", null, null, "TM_AtronachsShadowstep", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.64f),

            new(10265, "k_mblast_rend", "rwom.tm_mindblast", null, null, "TM_MindBlast", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10266, "k_mblast_swift", "rwom.tm_mindblast", null, null, "TM_MindBlast", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10267, "k_mblast_void", "rwom.tm_mindblast", null, null, "TM_MindBlast", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10268, "k_ebarr_heavy", "rwom.tm_eldritchbarrage", null, null, "TM_EldritchBarrage", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10269, "k_ebarr_wide", "rwom.tm_eldritchbarrage", null, null, "TM_EldritchBarrage", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10270, "k_ebarr_void", "rwom.tm_eldritchbarrage", null, null, "TM_EldritchBarrage", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(10271, "k_ocharge_frugal", "rwom.tm_overcharge", null, null, "TM_Overcharge", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10272, "k_ocharge_swift", "rwom.tm_overcharge", null, null, "TM_Overcharge", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10273, "k_ocharge_wild", "rwom.tm_overcharge", null, null, "TM_Overcharge", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(10274, "k_farmor_firm", "rwom.tm_frostarmor", null, null, "TM_FrostArmor", manaRefundPct: 0.20f, isUniversal: true, branch: B.Classic),
            new(10275, "k_farmor_swift", "rwom.tm_frostarmor", null, null, "TM_FrostArmor", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10276, "k_farmor_void", "rwom.tm_frostarmor", null, null, "TM_FrostArmor", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10277, "k_incin_sear", "rwom.tm_incinerate", null, null, "TM_Incinerate", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10278, "k_incin_swift", "rwom.tm_incinerate", null, null, "TM_Incinerate", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10279, "k_incin_wild", "rwom.tm_incinerate", null, null, "TM_Incinerate", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10280, "k_mtrain_frugal", "rwom.tm_magictraining", null, null, "TM_MagicTraining", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10281, "k_mtrain_swift", "rwom.tm_magictraining", null, null, "TM_MagicTraining", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10282, "k_mtrain_ley", "rwom.tm_magictraining", null, null, "TM_MagicTraining", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true, leyThreshold: 0.60f, leyManaRefundPct: 0.25f),

            new(10283, "k_cflash_frugal", "rwom.tm_chromaticflash", null, null, "TM_ChromaticFlash", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10284, "k_cflash_swift", "rwom.tm_chromaticflash", null, null, "TM_ChromaticFlash", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10285, "k_cflash_wild", "rwom.tm_chromaticflash", null, null, "TM_ChromaticFlash", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10286, "k_effulg_surge", "rwom.tm_effulgence", null, null, "TM_Effulgence", manaRefundFlat: 0.12f, isUniversal: true, branch: B.Classic),
            new(10287, "k_effulg_swift", "rwom.tm_effulgence", null, null, "TM_Effulgence", cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10288, "k_effulg_anima", "rwom.tm_effulgence", null, null, "TM_Effulgence", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(10289, "k_aflames_sear", "rwom.tm_astralflames", null, null, "TM_AstralFlames", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10290, "k_aflames_wide", "rwom.tm_astralflames", null, null, "TM_AstralFlames", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10291, "k_aflames_wild", "rwom.tm_astralflames", null, null, "TM_AstralFlames", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10292, "k_bstar_deep", "rwom.tm_blackstar", null, null, "TM_BlackStar", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10293, "k_bstar_swift", "rwom.tm_blackstar", null, null, "TM_BlackStar", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10294, "k_bstar_void", "rwom.tm_blackstar", null, null, "TM_BlackStar", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10295, "k_hseal_heavy", "rwom.tm_heavenlyseal", null, null, "TM_HeavenlySeal", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10296, "k_hseal_swift", "rwom.tm_heavenlyseal", null, null, "TM_HeavenlySeal", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10297, "k_hseal_anima", "rwom.tm_heavenlyseal", null, null, "TM_HeavenlySeal", damageFactor: 1.10f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10298, "k_horo_frugal", "rwom.tm_horoscope", null, null, "TM_Horoscope", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10299, "k_horo_swift", "rwom.tm_horoscope", null, null, "TM_Horoscope", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10300, "k_horo_anima", "rwom.tm_horoscope", null, null, "TM_Horoscope", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10301, "k_divin_frugal", "rwom.tm_divination", null, null, "TM_Divination", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10302, "k_divin_swift", "rwom.tm_divination", null, null, "TM_Divination", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10303, "k_divin_ley", "rwom.tm_divination", null, null, "TM_Divination", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, leyThreshold: 0.60f, leyManaRefundPct: 0.25f),

            new(10304, "k_cguid_pure", "rwom.tm_celestialguidance", null, null, "TM_CelestialGuidance", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10305, "k_cguid_swift", "rwom.tm_celestialguidance", null, null, "TM_CelestialGuidance", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10306, "k_cguid_anima", "rwom.tm_celestialguidance", null, null, "TM_CelestialGuidance", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10307, "k_pforce_frugal", "rwom.tm_planetaryforce", null, null, "TM_PlanetaryForce", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10308, "k_pforce_swift", "rwom.tm_planetaryforce", null, null, "TM_PlanetaryForce", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10309, "k_pforce_anima", "rwom.tm_planetaryforce", null, null, "TM_PlanetaryForce", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(10310, "k_gexp_frugal", "rwom.tm_grandexpanse", null, null, "TM_GrandExpanse", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10311, "k_gexp_swift", "rwom.tm_grandexpanse", null, null, "TM_GrandExpanse", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10312, "k_gexp_anima", "rwom.tm_grandexpanse", null, null, "TM_GrandExpanse", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 1.00f, aetherBurstStrength: 0.85f),

            new(10313, "k_disarm_deft", "rwom.tm_disarm", null, null, "TM_Disarm", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10314, "k_disarm_swift", "rwom.tm_disarm", null, null, "TM_Disarm", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10315, "k_disarm_void", "rwom.tm_disarm", null, null, "TM_Disarm", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10316, "k_spact_deep", "rwom.tm_sacrificialpact", null, null, "TM_SacrificialPact", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10317, "k_spact_swift", "rwom.tm_sacrificialpact", null, null, "TM_SacrificialPact", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10318, "k_spact_necro", "rwom.tm_sacrificialpact", null, null, "TM_SacrificialPact", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.95f, aetherBurstStrength: 0.82f),

            new(10319, "k_flheal_pure", "rwom.tm_flashheal", null, null, "TM_FlashHeal", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10320, "k_flheal_swift", "rwom.tm_flashheal", null, null, "TM_FlashHeal", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10321, "k_flheal_anima", "rwom.tm_flashheal", null, null, "TM_FlashHeal", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10322, "k_flight_frugal", "rwom.tm_fleetinglight", null, null, "TM_FleetingLight", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10323, "k_flight_swift", "rwom.tm_fleetinglight", null, null, "TM_FleetingLight", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10324, "k_flight_anima", "rwom.tm_fleetinglight", null, null, "TM_FleetingLight", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10325, "k_radi_flare", "rwom.tm_radiance", null, null, "TM_Radiance", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10326, "k_radi_swift", "rwom.tm_radiance", null, null, "TM_Radiance", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10327, "k_radi_anima", "rwom.tm_radiance", null, null, "TM_Radiance", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10328, "k_refulg_beam", "rwom.tm_refulgence", null, null, "TM_Refulgence", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10329, "k_refulg_swift", "rwom.tm_refulgence", null, null, "TM_Refulgence", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10330, "k_refulg_wild", "rwom.tm_refulgence", null, null, "TM_Refulgence", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10331, "k_dbreak_heavy", "rwom.tm_daybreak", null, null, "TM_Daybreak", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10332, "k_dbreak_wide", "rwom.tm_daybreak", null, null, "TM_Daybreak", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10333, "k_dbreak_anima", "rwom.tm_daybreak", null, null, "TM_Daybreak", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.90f, aetherBurstStrength: 0.80f),

            new(10334, "k_renew_frugal", "rwom.tm_renew", null, null, "TM_Renew", manaRefundPct: 0.28f, isUniversal: true, branch: B.Classic),
            new(10335, "k_renew_swift", "rwom.tm_renew", null, null, "TM_Renew", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10336, "k_renew_anima", "rwom.tm_renew", null, null, "TM_Renew", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10337, "k_bitem_frugal", "rwom.tm_blessitem", null, null, "TM_BlessItem", manaRefundPct: 0.28f, isUniversal: true, branch: B.Classic),
            new(10338, "k_bitem_swift", "rwom.tm_blessitem", null, null, "TM_BlessItem", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10339, "k_bitem_anima", "rwom.tm_blessitem", null, null, "TM_BlessItem", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10340, "k_fmiss_heavy", "rwom.tm_forcemissile", null, null, "TM_ForceMissile", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10341, "k_fmiss_swift", "rwom.tm_forcemissile", null, null, "TM_ForceMissile", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10342, "k_fmiss_wild", "rwom.tm_forcemissile", null, null, "TM_ForceMissile", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10343, "k_3rburst_heavy", "rwom.tm_threeroundburst", null, null, "TM_ThreeRoundBurst", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10344, "k_3rburst_swift", "rwom.tm_threeroundburst", null, null, "TM_ThreeRoundBurst", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10345, "k_3rburst_void", "rwom.tm_threeroundburst", null, null, "TM_ThreeRoundBurst", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10346, "k_gshot_pierce", "rwom.tm_ghostshot", null, null, "TM_GhostShot", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10347, "k_gshot_swift", "rwom.tm_ghostshot", null, null, "TM_GhostShot", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10348, "k_gshot_void", "rwom.tm_ghostshot", null, null, "TM_GhostShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10349, "k_tmark_heavy", "rwom.tm_targetmarker", null, null, "TM_TargetMarker", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10350, "k_tmark_wide", "rwom.tm_targetmarker", null, null, "TM_TargetMarker", radiusFactor: 1.30f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10351, "k_tmark_wild", "rwom.tm_targetmarker", null, null, "TM_TargetMarker", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(10352, "k_pshot_volt", "rwom.tm_polaricshot", null, null, "TM_PolaricShot", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10353, "k_pshot_swift", "rwom.tm_polaricshot", null, null, "TM_PolaricShot", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10354, "k_pshot_wild", "rwom.tm_polaricshot", null, null, "TM_PolaricShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10355, "k_btime_frugal", "rwom.tm_bullettime", null, null, "TM_BulletTime", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10356, "k_btime_swift", "rwom.tm_bullettime", null, null, "TM_BulletTime", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10357, "k_btime_ley", "rwom.tm_bullettime", null, null, "TM_BulletTime", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(10358, "k_imbue_deep", "rwom.tm_imbue", null, null, "TM_Imbue", manaRefundFlat: 0.10f, isUniversal: true, branch: B.Classic),
            new(10359, "k_imbue_swift", "rwom.tm_imbue", null, null, "TM_Imbue", cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10360, "k_imbue_ley", "rwom.tm_imbue", null, null, "TM_Imbue", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, manaRefundFlat: 0.05f),

            new(10361, "k_iopain_deep", "rwom.tm_illusionofpain", null, null, "TM_IllusionOfPain", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10362, "k_iopain_swift", "rwom.tm_illusionofpain", null, null, "TM_IllusionOfPain", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10363, "k_iopain_void", "rwom.tm_illusionofpain", null, null, "TM_IllusionOfPain", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10364, "k_aovld_frugal", "rwom.tm_arcaneoverload", null, null, "TM_ArcaneOverload", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10365, "k_aovld_swift", "rwom.tm_arcaneoverload", null, null, "TM_ArcaneOverload", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10366, "k_aovld_void", "rwom.tm_arcaneoverload", null, null, "TM_ArcaneOverload", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10367, "k_sblade_keen", "rwom.tm_shadowblade", null, null, "TM_Shadowblade", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10368, "k_sblade_wide", "rwom.tm_shadowblade", null, null, "TM_Shadowblade", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, branch: B.Tactical),
            new(10369, "k_sblade_void", "rwom.tm_shadowblade", null, null, "TM_Shadowblade", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10370, "k_bkout_deep", "rwom.tm_blackout", null, null, "TM_Blackout", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10371, "k_bkout_swift", "rwom.tm_blackout", null, null, "TM_Blackout", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10372, "k_bkout_void", "rwom.tm_blackout", null, null, "TM_Blackout", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10373, "k_distort_frugal", "rwom.tm_distortion", null, null, "TM_Distortion", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10374, "k_distort_swift", "rwom.tm_distortion", null, null, "TM_Distortion", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10375, "k_distort_void", "rwom.tm_distortion", null, null, "TM_Distortion", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(10376, "k_doton_wide", "rwom.tm_doton", null, null, "TM_Doton", radiusFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10377, "k_doton_swift", "rwom.tm_doton", null, null, "TM_Doton", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10378, "k_doton_anima", "rwom.tm_doton", null, null, "TM_Doton", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10379, "k_bbliz_chill", "rwom.tm_blackblizzard", null, null, "TM_BlackBlizzard", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10380, "k_bbliz_wide", "rwom.tm_blackblizzard", null, null, "TM_BlackBlizzard", radiusFactor: 1.28f, manaCostFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10381, "k_bbliz_void", "rwom.tm_blackblizzard", null, null, "TM_BlackBlizzard", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10382, "k_bfire_sear", "rwom.tm_blackfire", null, null, "TM_BlackFire", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10383, "k_bfire_wide", "rwom.tm_blackfire", null, null, "TM_BlackFire", radiusFactor: 1.25f, manaCostFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10384, "k_bfire_wild", "rwom.tm_blackfire", null, null, "TM_BlackFire", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.64f),

            new(10385, "k_bthun_bolt", "rwom.tm_blackthunder", null, null, "TM_BlackThunder", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10386, "k_bthun_swift", "rwom.tm_blackthunder", null, null, "TM_BlackThunder", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10387, "k_bthun_wild", "rwom.tm_blackthunder", null, null, "TM_BlackThunder", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10388, "k_blizga_heavy", "rwom.tm_blizzaga", null, null, "TM_Blizzaga", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10389, "k_blizga_wide", "rwom.tm_blizzaga", null, null, "TM_Blizzaga", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10390, "k_blizga_void", "rwom.tm_blizzaga", null, null, "TM_Blizzaga", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10391, "k_firga_heavy", "rwom.tm_firaga", null, null, "TM_Firaga", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10392, "k_firga_wide", "rwom.tm_firaga", null, null, "TM_Firaga", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10393, "k_firga_wild", "rwom.tm_firaga", null, null, "TM_Firaga", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10394, "k_thunga_heavy", "rwom.tm_thundaga", null, null, "TM_Thundaga", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10395, "k_thunga_swift", "rwom.tm_thundaga", null, null, "TM_Thundaga", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10396, "k_thunga_wild", "rwom.tm_thundaga", null, null, "TM_Thundaga", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10397, "k_flare_nova", "rwom.tm_flare", null, null, "TM_Flare", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10398, "k_flare_wide", "rwom.tm_flare", null, null, "TM_Flare", radiusFactor: 1.20f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10399, "k_flare_wild", "rwom.tm_flare", null, null, "TM_Flare", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.95f, aetherBurstStrength: 0.82f),

            new(10400, "k_usoul_chill", "rwom.tm_umbralsoul", null, null, "TM_UmbralSoul", manaRefundFlat: 0.08f, isUniversal: true, branch: B.Classic),
            new(10401, "k_usoul_swift", "rwom.tm_umbralsoul", null, null, "TM_UmbralSoul", cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10402, "k_usoul_void", "rwom.tm_umbralsoul", null, null, "TM_UmbralSoul", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(10403, "k_amanip_frugal", "rwom.tm_aetherialmanipulation", null, null, "TM_AetherialManipulation", manaRefundFlat: 0.05f, isUniversal: true, branch: B.Classic),
            new(10404, "k_amanip_swift", "rwom.tm_aetherialmanipulation", null, null, "TM_AetherialManipulation", cooldownFactor: 0.72f, isUniversal: true, branch: B.Tactical),
            new(10405, "k_amanip_ley", "rwom.tm_aetherialmanipulation", null, null, "TM_AetherialManipulation", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(10406, "k_mward_firm", "rwom.tm_manaward", null, null, "TM_Manaward", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10407, "k_mward_swift", "rwom.tm_manaward", null, null, "TM_Manaward", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10408, "k_mward_ley", "rwom.tm_manaward", null, null, "TM_Manaward", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(10409, "k_despair_heavy", "rwom.tm_despair", null, null, "TM_Despair", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10410, "k_despair_swift", "rwom.tm_despair", null, null, "TM_Despair", cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10411, "k_despair_wild", "rwom.tm_despair", null, null, "TM_Despair", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10412, "k_scast_frugal", "rwom.tm_sharpcast", null, null, "TM_Sharpcast", manaRefundPct: 0.30f, isUniversal: true, branch: B.Classic),
            new(10413, "k_scast_swift", "rwom.tm_sharpcast", null, null, "TM_Sharpcast", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10414, "k_scast_ley", "rwom.tm_sharpcast", null, null, "TM_Sharpcast", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            // === Kure Magic M3 (139..209 = 213 choices: 10415..10627) ===
            new(10415, "k_xeno_catac", "rwom.tm_xenoglossy", null, null, "TM_Xenoglossy", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10416, "k_xeno_wide", "rwom.tm_xenoglossy", null, null, "TM_Xenoglossy", radiusFactor: 1.20f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10417, "k_xeno_void", "rwom.tm_xenoglossy", null, null, "TM_Xenoglossy", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 1.00f, aetherBurstStrength: 0.85f),

            new(10418, "k_csixte_heavy", "rwom.tm_contresixte", null, null, "TM_ContreSixte", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10419, "k_csixte_swift", "rwom.tm_contresixte", null, null, "TM_ContreSixte", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10420, "k_csixte_wild", "rwom.tm_contresixte", null, null, "TM_ContreSixte", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10421, "k_adloq_firm", "rwom.tm_adloquium", null, null, "TM_Adloquium", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10422, "k_adloq_swift", "rwom.tm_adloquium", null, null, "TM_Adloquium", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10423, "k_adloq_anima", "rwom.tm_adloquium", null, null, "TM_Adloquium", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10424, "k_deptac_firm", "rwom.tm_deploymenttactics", null, null, "TM_DeploymentTactics", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10425, "k_deptac_swift", "rwom.tm_deploymenttactics", null, null, "TM_DeploymentTactics", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10426, "k_deptac_anima", "rwom.tm_deploymenttactics", null, null, "TM_DeploymentTactics", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10427, "k_sshield_firm", "rwom.tm_sacredshield", null, null, "TM_SacredShield", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10428, "k_sshield_swift", "rwom.tm_sacredshield", null, null, "TM_SacredShield", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10429, "k_sshield_anima", "rwom.tm_sacredshield", null, null, "TM_SacredShield", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10430, "k_lumin_frugal", "rwom.tm_luminosity", null, null, "TM_Luminosity", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10431, "k_lumin_swift", "rwom.tm_luminosity", null, null, "TM_Luminosity", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10432, "k_lumin_anima", "rwom.tm_luminosity", null, null, "TM_Luminosity", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10433, "k_bio_deep", "rwom.tm_bio", null, null, "TM_Bio", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10434, "k_bio_swift", "rwom.tm_bio", null, null, "TM_Bio", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10435, "k_bio_necro", "rwom.tm_bio", null, null, "TM_Bio", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10436, "k_broil_sear", "rwom.tm_broil", null, null, "TM_Broil", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10437, "k_broil_swift", "rwom.tm_broil", null, null, "TM_Broil", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10438, "k_broil_wild", "rwom.tm_broil", null, null, "TM_Broil", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10439, "k_cstrat_frugal", "rwom.tm_chainstratagem", null, null, "TM_ChainStratagem", manaRefundPct: 0.28f, isUniversal: true, branch: B.Classic),
            new(10440, "k_cstrat_swift", "rwom.tm_chainstratagem", null, null, "TM_ChainStratagem", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10441, "k_cstrat_void", "rwom.tm_chainstratagem", null, null, "TM_ChainStratagem", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10442, "k_sseraph_frugal", "rwom.tm_summonseraph", null, null, "TM_SummonSeraph", manaRefundFlat: 0.08f, isUniversal: true, branch: B.Classic),
            new(10443, "k_sseraph_swift", "rwom.tm_summonseraph", null, null, "TM_SummonSeraph", cooldownFactor: 0.72f, isUniversal: true, branch: B.Tactical),
            new(10444, "k_sseraph_anima", "rwom.tm_summonseraph", null, null, "TM_SummonSeraph", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(10445, "k_feybl_frugal", "rwom.tm_feyblessing", null, null, "TM_FeyBlessing", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10446, "k_feybl_swift", "rwom.tm_feyblessing", null, null, "TM_FeyBlessing", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10447, "k_feybl_anima", "rwom.tm_feyblessing", null, null, "TM_FeyBlessing", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10448, "k_glight_frugal", "rwom.tm_guidinglight", null, null, "TM_GuidingLight", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10449, "k_glight_swift", "rwom.tm_guidinglight", null, null, "TM_GuidingLight", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10450, "k_glight_anima", "rwom.tm_guidinglight", null, null, "TM_GuidingLight", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 1.00f, aetherBurstStrength: 0.85f),

            new(10451, "k_soath_frugal", "rwom.tm_swordoath", null, null, "TM_SwordOath", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10452, "k_soath_swift", "rwom.tm_swordoath", null, null, "TM_SwordOath", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10453, "k_soath_anima", "rwom.tm_swordoath", null, null, "TM_SwordOath", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(10454, "k_gheart_heavy", "rwom.tm_glacialheart", null, null, "TM_GlacialHeart", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10455, "k_gheart_wide", "rwom.tm_glacialheart", null, null, "TM_GlacialHeart", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10456, "k_gheart_void", "rwom.tm_glacialheart", null, null, "TM_GlacialHeart", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10457, "k_bulwark_firm", "rwom.tm_bulwark", null, null, "TM_Bulwark", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10458, "k_bulwark_swift", "rwom.tm_bulwark", null, null, "TM_Bulwark", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10459, "k_bulwark_anima", "rwom.tm_bulwark", null, null, "TM_Bulwark", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10460, "k_ovwhg_heavy", "rwom.tm_overwhelmg", null, null, "TM_OverwhelmG", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10461, "k_ovwhg_swift", "rwom.tm_overwhelmg", null, null, "TM_OverwhelmG", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10462, "k_ovwhg_anima", "rwom.tm_overwhelmg", null, null, "TM_OverwhelmG", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10463, "k_coscorn_deep", "rwom.tm_circleofscorn", null, null, "TM_CircleOfScorn", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10464, "k_coscorn_swift", "rwom.tm_circleofscorn", null, null, "TM_CircleOfScorn", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10465, "k_coscorn_wild", "rwom.tm_circleofscorn", null, null, "TM_CircleOfScorn", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10466, "k_pperf_frugal", "rwom.tm_pitchperfect", null, null, "TM_PitchPerfect", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10467, "k_pperf_swift", "rwom.tm_pitchperfect", null, null, "TM_PitchPerfect", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10468, "k_pperf_ley", "rwom.tm_pitchperfect", null, null, "TM_PitchPerfect", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10469, "k_sbite_heavy", "rwom.tm_shadowbite", null, null, "TM_Shadowbite", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10470, "k_sbite_swift", "rwom.tm_shadowbite", null, null, "TM_Shadowbite", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10471, "k_sbite_void", "rwom.tm_shadowbite", null, null, "TM_Shadowbite", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10472, "k_rodeath_heavy", "rwom.tm_rainofdeath", null, null, "TM_RainOfDeath", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10473, "k_rodeath_swift", "rwom.tm_rainofdeath", null, null, "TM_RainOfDeath", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10474, "k_rodeath_void", "rwom.tm_rainofdeath", null, null, "TM_RainOfDeath", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10475, "k_seren_frugal", "rwom.tm_serenade", null, null, "TM_Serenade", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10476, "k_seren_swift", "rwom.tm_serenade", null, null, "TM_Serenade", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10477, "k_seren_anima", "rwom.tm_serenade", null, null, "TM_Serenade", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10478, "k_wpaean_firm", "rwom.tm_wardenspaean", null, null, "TM_WardensPaean", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10479, "k_wpaean_swift", "rwom.tm_wardenspaean", null, null, "TM_WardensPaean", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10480, "k_wpaean_anima", "rwom.tm_wardenspaean", null, null, "TM_WardensPaean", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10481, "k_improm_frugal", "rwom.tm_impromptu", null, null, "TM_Impromptu", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10482, "k_improm_swift", "rwom.tm_impromptu", null, null, "TM_Impromptu", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10483, "k_improm_ley", "rwom.tm_impromptu", null, null, "TM_Impromptu", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(10484, "k_tewer_frugal", "rwom.tm_theewer", null, null, "TM_TheEwer", manaRefundPct: 0.30f, isUniversal: true, branch: B.Classic),
            new(10485, "k_tewer_swift", "rwom.tm_theewer", null, null, "TM_TheEwer", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10486, "k_tewer_ley", "rwom.tm_theewer", null, null, "TM_TheEwer", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, leyThreshold: 0.60f, leyManaRefundPct: 0.25f),

            new(10487, "k_locrowns_pure", "rwom.tm_ladyofcrowns", null, null, "TM_LadyOfCrowns", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10488, "k_locrowns_swift", "rwom.tm_ladyofcrowns", null, null, "TM_LadyOfCrowns", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10489, "k_locrowns_anima", "rwom.tm_ladyofcrowns", null, null, "TM_LadyOfCrowns", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10490, "k_holdem_wide", "rwom.tm_holdem", null, null, "TM_HoldEm", radiusFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10491, "k_holdem_swift", "rwom.tm_holdem", null, null, "TM_HoldEm", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10492, "k_holdem_anima", "rwom.tm_holdem", null, null, "TM_HoldEm", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10493, "k_sohand_frugal", "rwom.tm_sleightofhand", null, null, "TM_SleightOfHand", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10494, "k_sohand_swift", "rwom.tm_sleightofhand", null, null, "TM_SleightOfHand", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10495, "k_sohand_wild", "rwom.tm_sleightofhand", null, null, "TM_SleightOfHand", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(10496, "k_spread_heavy", "rwom.tm_spread", null, null, "TM_Spread", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10497, "k_spread_wide", "rwom.tm_spread", null, null, "TM_Spread", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10498, "k_spread_wild", "rwom.tm_spread", null, null, "TM_Spread", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10499, "k_destiny_frugal", "rwom.tm_destiny", null, null, "TM_Destiny", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10500, "k_destiny_swift", "rwom.tm_destiny", null, null, "TM_Destiny", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10501, "k_destiny_void", "rwom.tm_destiny", null, null, "TM_Destiny", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10502, "k_sdraw_surge", "rwom.tm_sleevedraw", null, null, "TM_SleeveDraw", manaRefundFlat: 0.10f, isUniversal: true, branch: B.Classic),
            new(10503, "k_sdraw_swift", "rwom.tm_sleevedraw", null, null, "TM_SleeveDraw", cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10504, "k_sdraw_ley", "rwom.tm_sleevedraw", null, null, "TM_SleeveDraw", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true, manaRefundFlat: 0.05f),

            new(10505, "k_erase_pure", "rwom.tm_erase", null, null, "TM_Erase", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10506, "k_erase_swift", "rwom.tm_erase", null, null, "TM_Erase", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10507, "k_erase_anima", "rwom.tm_erase", null, null, "TM_Erase", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10508, "k_hyosho_keen", "rwom.tm_hyoshoranryu", null, null, "TM_HyoshoRanryu", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10509, "k_hyosho_swift", "rwom.tm_hyoshoranryu", null, null, "TM_HyoshoRanryu", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10510, "k_hyosho_void", "rwom.tm_hyoshoranryu", null, null, "TM_HyoshoRanryu", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10511, "k_using_deep", "rwom.tm_unstablesingularity", null, null, "TM_UnstableSingularity", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10512, "k_using_swift", "rwom.tm_unstablesingularity", null, null, "TM_UnstableSingularity", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10513, "k_using_void", "rwom.tm_unstablesingularity", null, null, "TM_UnstableSingularity", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(10514, "k_crune_frugal", "rwom.tm_createrune", null, null, "TM_CreateRune", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10515, "k_crune_swift", "rwom.tm_createrune", null, null, "TM_CreateRune", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10516, "k_crune_ley", "rwom.tm_createrune", null, null, "TM_CreateRune", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true, leyThreshold: 0.60f, leyManaRefundPct: 0.25f),

            // Rune Knight (rune-funded; no manaCostFactor)
            new(10517, "k_rkblink_surge", "rwom.tm_blinkstep", null, null, "TM_Blinkstep", manaRefundFlat: 0.04f, isUniversal: true, branch: B.Classic),
            new(10518, "k_rkblink_swift", "rwom.tm_blinkstep", null, null, "TM_Blinkstep", cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10519, "k_rkblink_anima", "rwom.tm_blinkstep", null, null, "TM_Blinkstep", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10520, "k_rkchain_heavy", "rwom.tm_chainsoflight", null, null, "TM_ChainsOfLight", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10521, "k_rkchain_swift", "rwom.tm_chainsoflight", null, null, "TM_ChainsOfLight", cooldownFactor: 0.70f, manaRefundFlat: 0.03f, isUniversal: true, branch: B.Tactical),
            new(10522, "k_rkchain_anima", "rwom.tm_chainsoflight", null, null, "TM_ChainsOfLight", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10523, "k_rkbest_surge", "rwom.tm_bestow", null, null, "TM_Bestow", manaRefundFlat: 0.06f, isUniversal: true, branch: B.Classic),
            new(10524, "k_rkbest_swift", "rwom.tm_bestow", null, null, "TM_Bestow", cooldownFactor: 0.72f, isUniversal: true, branch: B.Tactical),
            new(10525, "k_rkbest_anima", "rwom.tm_bestow", null, null, "TM_Bestow", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10526, "k_rkdrain_surge", "rwom.tm_drain", null, null, "TM_Drain", manaRefundFlat: 0.08f, isUniversal: true, branch: B.Classic),
            new(10527, "k_rkdrain_swift", "rwom.tm_drain", null, null, "TM_Drain", cooldownFactor: 0.72f, isUniversal: true, branch: B.Tactical),
            new(10528, "k_rkdrain_void", "rwom.tm_drain", null, null, "TM_Drain", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10529, "k_rkbfury_surge", "rwom.tm_blessingoffury", null, null, "TM_BlessingOfFury", manaRefundFlat: 0.06f, isUniversal: true, branch: B.Classic),
            new(10530, "k_rkbfury_swift", "rwom.tm_blessingoffury", null, null, "TM_BlessingOfFury", cooldownFactor: 0.70f, manaRefundFlat: 0.03f, isUniversal: true, branch: B.Tactical),
            new(10531, "k_rkbfury_wild", "rwom.tm_blessingoffury", null, null, "TM_BlessingOfFury", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10532, "k_rkblight_surge", "rwom.tm_blessingofflight", null, null, "TM_BlessingOfLight", manaRefundFlat: 0.06f, isUniversal: true, branch: B.Classic),
            new(10533, "k_rkblight_swift", "rwom.tm_blessingofflight", null, null, "TM_BlessingOfLight", cooldownFactor: 0.70f, manaRefundFlat: 0.03f, isUniversal: true, branch: B.Tactical),
            new(10534, "k_rkblight_anima", "rwom.tm_blessingofflight", null, null, "TM_BlessingOfLight", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10535, "k_rkbcour_surge", "rwom.tm_blessingofcourage", null, null, "TM_BlessingOfCourage", manaRefundFlat: 0.06f, isUniversal: true, branch: B.Classic),
            new(10536, "k_rkbcour_swift", "rwom.tm_blessingofcourage", null, null, "TM_BlessingOfCourage", cooldownFactor: 0.70f, manaRefundFlat: 0.03f, isUniversal: true, branch: B.Tactical),
            new(10537, "k_rkbcour_anima", "rwom.tm_blessingofcourage", null, null, "TM_BlessingOfCourage", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10538, "k_rkorb_heavy", "rwom.tm_orboflight", null, null, "TM_OrbOfLight", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10539, "k_rkorb_wide", "rwom.tm_orboflight", null, null, "TM_OrbOfLight", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10540, "k_rkorb_anima", "rwom.tm_orboflight", null, null, "TM_OrbOfLight", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10541, "k_rkrefl_surge", "rwom.tm_reflect", null, null, "TM_Reflect", manaRefundFlat: 0.08f, isUniversal: true, branch: B.Classic),
            new(10542, "k_rkrefl_swift", "rwom.tm_reflect", null, null, "TM_Reflect", cooldownFactor: 0.70f, manaRefundFlat: 0.04f, isUniversal: true, branch: B.Tactical),
            new(10543, "k_rkrefl_anima", "rwom.tm_reflect", null, null, "TM_Reflect", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10544, "k_rkbale_heavy", "rwom.tm_balefire", null, null, "TM_Balefire", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10545, "k_rkbale_wide", "rwom.tm_balefire", null, null, "TM_Balefire", radiusFactor: 1.25f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10546, "k_rkbale_wild", "rwom.tm_balefire", null, null, "TM_Balefire", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 1.00f, aetherBurstStrength: 0.85f),

            new(10547, "k_devc_harvest", "rwom.tm_devourcorpse", null, null, "TM_DevourCorpse", manaRefundFlat: 0.08f, isUniversal: true, branch: B.Classic),
            new(10548, "k_devc_swift", "rwom.tm_devourcorpse", null, null, "TM_DevourCorpse", cooldownFactor: 0.70f, manaRefundFlat: 0.04f, isUniversal: true, branch: B.Tactical),
            new(10549, "k_devc_necro", "rwom.tm_devourcorpse", null, null, "TM_DevourCorpse", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10550, "k_devm_siphon", "rwom.tm_devourmana", null, null, "TM_DevourMana", manaRefundPct: 0.30f, isUniversal: true, branch: B.Classic),
            new(10551, "k_devm_swift", "rwom.tm_devourmana", null, null, "TM_DevourMana", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10552, "k_devm_necro", "rwom.tm_devourmana", null, null, "TM_DevourMana", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10553, "k_devcr_rend", "rwom.tm_devourcreature", null, null, "TM_DevourCreature", manaRefundFlat: 0.06f, isUniversal: true, branch: B.Classic),
            new(10554, "k_devcr_swift", "rwom.tm_devourcreature", null, null, "TM_DevourCreature", cooldownFactor: 0.72f, isUniversal: true, branch: B.Tactical),
            new(10555, "k_devcr_necro", "rwom.tm_devourcreature", null, null, "TM_DevourCreature", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10556, "k_barkc_firm", "rwom.tm_barkskinc", null, null, "TM_BarkskinC", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10557, "k_barkc_swift", "rwom.tm_barkskinc", null, null, "TM_BarkskinC", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10558, "k_barkc_anima", "rwom.tm_barkskinc", null, null, "TM_BarkskinC", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10559, "k_twindc_surge", "rwom.tm_tailwindc", null, null, "TM_TailwindC", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10560, "k_twindc_swift", "rwom.tm_tailwindc", null, null, "TM_TailwindC", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10561, "k_twindc_wild", "rwom.tm_tailwindc", null, null, "TM_TailwindC", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10562, "k_awallc_firm", "rwom.tm_arcanewallc", null, null, "TM_ArcaneWallC", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10563, "k_awallc_swift", "rwom.tm_arcanewallc", null, null, "TM_ArcaneWallC", manaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, branch: B.Tactical),
            new(10564, "k_awallc_ley", "rwom.tm_arcanewallc", null, null, "TM_ArcaneWallC", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10565, "k_clrmc_lucid", "rwom.tm_clearmindc", null, null, "TM_ClearMindC", manaRefundFlat: 0.08f, isUniversal: true, branch: B.Classic),
            new(10566, "k_clrmc_swift", "rwom.tm_clearmindc", null, null, "TM_ClearMindC", cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10567, "k_clrmc_ley", "rwom.tm_clearmindc", null, null, "TM_ClearMindC", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.64f, aetherAtCaster: true, manaRefundFlat: 0.04f),

            new(10568, "k_lstar_draw", "rwom.tm_luckystar", null, null, "TM_LuckyStar", manaRefundFlat: 0.08f, isUniversal: true, branch: B.Classic),
            new(10569, "k_lstar_swift", "rwom.tm_luckystar", null, null, "TM_LuckyStar", cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10570, "k_lstar_ley", "rwom.tm_luckystar", null, null, "TM_LuckyStar", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.64f, aetherAtCaster: true, manaRefundFlat: 0.04f),

            new(10571, "k_hboltc_heavy", "rwom.tm_hammerboltc", null, null, "TM_HammerBoltC", damageFactor: 1.30f, isUniversal: true, branch: B.Classic),
            new(10572, "k_hboltc_swift", "rwom.tm_hammerboltc", null, null, "TM_HammerBoltC", manaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, branch: B.Tactical),
            new(10573, "k_hboltc_anima", "rwom.tm_hammerboltc", null, null, "TM_HammerBoltC", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10574, "k_retribc_firm", "rwom.tm_retributionc", null, null, "TM_RetributionC", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10575, "k_retribc_swift", "rwom.tm_retributionc", null, null, "TM_RetributionC", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10576, "k_retribc_anima", "rwom.tm_retributionc", null, null, "TM_RetributionC", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10577, "k_tauntc_frugal", "rwom.tm_tauntc", null, null, "TM_TauntC", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10578, "k_tauntc_swift", "rwom.tm_tauntc", null, null, "TM_TauntC", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10579, "k_tauntc_wild", "rwom.tm_tauntc", null, null, "TM_TauntC", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f, aetherAtCaster: true),

            new(10580, "k_fshad_cleave", "rwom.tm_floodofshadow", null, null, "TM_FloodOfShadow", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10581, "k_fshad_swift", "rwom.tm_floodofshadow", null, null, "TM_FloodOfShadow", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10582, "k_fshad_necro", "rwom.tm_floodofshadow", null, null, "TM_FloodOfShadow", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10583, "k_delir_deep", "rwom.tm_delirium", null, null, "TM_Delirium", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10584, "k_delir_swift", "rwom.tm_delirium", null, null, "TM_Delirium", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10585, "k_delir_necro", "rwom.tm_delirium", null, null, "TM_Delirium", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f, aetherAtCaster: true),

            new(10586, "k_bsiph_drain", "rwom.tm_bloodsiphon", null, null, "TM_BloodSiphon", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10587, "k_bsiph_swift", "rwom.tm_bloodsiphon", null, null, "TM_BloodSiphon", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10588, "k_bsiph_necro", "rwom.tm_bloodsiphon", null, null, "TM_BloodSiphon", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10589, "k_dnova_heavy", "rwom.tm_deathnova", null, null, "TM_DeathNova", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10590, "k_dnova_wide", "rwom.tm_deathnova", null, null, "TM_DeathNova", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10591, "k_dnova_necro", "rwom.tm_deathnova", null, null, "TM_DeathNova", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(10592, "k_ssurv_harvest", "rwom.tm_solesurvivor", null, null, "TM_SoleSurvivor", manaRefundPct: 0.35f, isUniversal: true, branch: B.Classic),
            new(10593, "k_ssurv_swift", "rwom.tm_solesurvivor", null, null, "TM_SoleSurvivor", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: B.Tactical),
            new(10594, "k_ssurv_necro", "rwom.tm_solesurvivor", null, null, "TM_SoleSurvivor", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10595, "k_dmind_firm", "rwom.tm_darkmind", null, null, "TM_DarkMind", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10596, "k_dmind_swift", "rwom.tm_darkmind", null, null, "TM_DarkMind", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10597, "k_dmind_necro", "rwom.tm_darkmind", null, null, "TM_DarkMind", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(10598, "k_codark_frugal", "rwom.tm_callofdarkness", null, null, "TM_CallOfDarkness", manaRefundPct: 0.28f, isUniversal: true, branch: B.Classic),
            new(10599, "k_codark_swift", "rwom.tm_callofdarkness", null, null, "TM_CallOfDarkness", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10600, "k_codark_necro", "rwom.tm_callofdarkness", null, null, "TM_CallOfDarkness", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(10601, "k_oblat_heavy", "rwom.tm_oblation", null, null, "TM_Oblation", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10602, "k_oblat_wide", "rwom.tm_oblation", null, null, "TM_Oblation", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10603, "k_oblat_necro", "rwom.tm_oblation", null, null, "TM_Oblation", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f, aetherAtCaster: true),

            new(10604, "k_ssheath_firm", "rwom.tm_stonesheath", null, null, "TM_StoneSheath", manaRefundPct: 0.22f, isUniversal: true, branch: B.Classic),
            new(10605, "k_ssheath_swift", "rwom.tm_stonesheath", null, null, "TM_StoneSheath", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10606, "k_ssheath_anima", "rwom.tm_stonesheath", null, null, "TM_StoneSheath", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(10607, "k_mwave_wide", "rwom.tm_magneticwave", null, null, "TM_MagneticWave", radiusFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10608, "k_mwave_swift", "rwom.tm_magneticwave", null, null, "TM_MagneticWave", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10609, "k_mwave_wild", "rwom.tm_magneticwave", null, null, "TM_MagneticWave", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f, aetherAtCaster: true),

            new(10610, "k_msurge_wide", "rwom.tm_magneticsurge", null, null, "TM_MagneticSurge", radiusFactor: 1.22f, isUniversal: true, branch: B.Classic),
            new(10611, "k_msurge_swift", "rwom.tm_magneticsurge", null, null, "TM_MagneticSurge", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10612, "k_msurge_wild", "rwom.tm_magneticsurge", null, null, "TM_MagneticSurge", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10613, "k_pdriv_heavy", "rwom.tm_piledriver", null, null, "TM_PileDriver", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10614, "k_pdriv_swift", "rwom.tm_piledriver", null, null, "TM_PileDriver", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10615, "k_pdriv_wild", "rwom.tm_piledriver", null, null, "TM_PileDriver", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10616, "k_maura_firm", "rwom.tm_magneticaura", null, null, "TM_MagneticAura", manaRefundPct: 0.25f, isUniversal: true, branch: B.Classic),
            new(10617, "k_maura_swift", "rwom.tm_magneticaura", null, null, "TM_MagneticAura", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: B.Tactical),
            new(10618, "k_maura_anima", "rwom.tm_magneticaura", null, null, "TM_MagneticAura", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10619, "k_erupt_heavy", "rwom.tm_eruption", null, null, "TM_Eruption", damageFactor: 1.28f, isUniversal: true, branch: B.Classic),
            new(10620, "k_erupt_wide", "rwom.tm_eruption", null, null, "TM_Eruption", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10621, "k_erupt_wild", "rwom.tm_eruption", null, null, "TM_Eruption", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(10622, "k_cearth_heavy", "rwom.tm_churningearth", null, null, "TM_ChurningEarth", damageFactor: 1.25f, isUniversal: true, branch: B.Classic),
            new(10623, "k_cearth_wide", "rwom.tm_churningearth", null, null, "TM_ChurningEarth", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, branch: B.Tactical),
            new(10624, "k_cearth_wild", "rwom.tm_churningearth", null, null, "TM_ChurningEarth", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.90f, aetherBurstStrength: 0.80f),

            new(10625, "k_flightw_frugal", "rwom.tm_flightw", null, null, "TM_FlightW", manaRefundPct: 0.28f, isUniversal: true, branch: B.Classic),
            new(10626, "k_flightw_swift", "rwom.tm_flightw", null, null, "TM_FlightW", manaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, branch: B.Tactical),
            new(10627, "k_flightw_wild", "rwom.tm_flightw", null, null, "TM_FlightW", isAetherBranch: true, isUniversal: true, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            // === Kure Might F1 (0..119 excl. TM_Silence = 119 powers = 357 choices: 10628..10984) ===
            new(10628, "k_scat_heavy", "rwom.tm_scattershot", null, null, "TM_Scattershot", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10629, "k_scat_swift", "rwom.tm_scattershot", null, null, "TM_Scattershot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10630, "k_scat_wild", "rwom.tm_scattershot", null, null, "TM_Scattershot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.64f),

            new(10631, "k_pblank_heavy", "rwom.tm_pointblank", null, null, "TM_PointBlank", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10632, "k_pblank_swift", "rwom.tm_pointblank", null, null, "TM_PointBlank", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10633, "k_pblank_wild", "rwom.tm_pointblank", null, null, "TM_PointBlank", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10634, "k_fpsh_heavy", "rwom.tm_flashpowdershells", null, null, "TM_FlashpowderShells", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10635, "k_fpsh_wide", "rwom.tm_flashpowdershells", null, null, "TM_FlashpowderShells", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10636, "k_fpsh_wild", "rwom.tm_flashpowdershells", null, null, "TM_FlashpowderShells", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10637, "k_dbsh_scorch", "rwom.tm_dragonsbreathshells", null, null, "TM_DragonsBreathShells", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10638, "k_dbsh_wide", "rwom.tm_dragonsbreathshells", null, null, "TM_DragonsBreathShells", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10639, "k_dbsh_wild", "rwom.tm_dragonsbreathshells", null, null, "TM_DragonsBreathShells", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10640, "k_hesh_blast", "rwom.tm_hiexplosiveshells", null, null, "TM_HiExplosiveShells", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10641, "k_hesh_wide", "rwom.tm_hiexplosiveshells", null, null, "TM_HiExplosiveShells", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10642, "k_hesh_wild", "rwom.tm_hiexplosiveshells", null, null, "TM_HiExplosiveShells", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10643, "k_mgel1_frugal", "rwom.tm_medigel1", null, null, "TM_Medigel1", staminaRefund: 0.16f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10644, "k_mgel1_swift", "rwom.tm_medigel1", null, null, "TM_Medigel1", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10645, "k_mgel1_anima", "rwom.tm_medigel1", null, null, "TM_Medigel1", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10646, "k_emerg1_frugal", "rwom.tm_emergency1", null, null, "TM_Emergency1", staminaRefund: 0.16f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10647, "k_emerg1_swift", "rwom.tm_emergency1", null, null, "TM_Emergency1", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10648, "k_emerg1_anima", "rwom.tm_emergency1", null, null, "TM_Emergency1", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(10649, "k_cdpain_frugal", "rwom.tm_combatdrugpain", null, null, "TM_CombatDrugPain", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10650, "k_cdpain_swift", "rwom.tm_combatdrugpain", null, null, "TM_CombatDrugPain", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10651, "k_cdpain_anima", "rwom.tm_combatdrugpain", null, null, "TM_CombatDrugPain", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10652, "k_cdmov_frugal", "rwom.tm_combatdrugmoving", null, null, "TM_CombatDrugMoving", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10653, "k_cdmov_swift", "rwom.tm_combatdrugmoving", null, null, "TM_CombatDrugMoving", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10654, "k_cdmov_wild", "rwom.tm_combatdrugmoving", null, null, "TM_CombatDrugMoving", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10655, "k_cdawa_frugal", "rwom.tm_combatdrugawareness", null, null, "TM_CombatDrugAwareness", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10656, "k_cdawa_swift", "rwom.tm_combatdrugawareness", null, null, "TM_CombatDrugAwareness", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10657, "k_cdawa_ley", "rwom.tm_combatdrugawareness", null, null, "TM_CombatDrugAwareness", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10658, "k_cdacc_frugal", "rwom.tm_combatdrugaccuracy", null, null, "TM_CombatDrugAccuracy", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10659, "k_cdacc_swift", "rwom.tm_combatdrugaccuracy", null, null, "TM_CombatDrugAccuracy", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10660, "k_cdacc_ley", "rwom.tm_combatdrugaccuracy", null, null, "TM_CombatDrugAccuracy", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10661, "k_purity_firm", "rwom.tm_purity", null, null, "TM_Purity", staminaRefund: 0.18f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10662, "k_purity_swift", "rwom.tm_purity", null, null, "TM_Purity", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10663, "k_purity_anima", "rwom.tm_purity", null, null, "TM_Purity", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10664, "k_equal_firm", "rwom.tm_equality", null, null, "TM_Equality", staminaRefund: 0.18f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10665, "k_equal_swift", "rwom.tm_equality", null, null, "TM_Equality", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10666, "k_equal_anima", "rwom.tm_equality", null, null, "TM_Equality", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10667, "k_malice_rend", "rwom.tm_malice", null, null, "TM_Malice", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10668, "k_malice_swift", "rwom.tm_malice", null, null, "TM_Malice", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10669, "k_malice_necro", "rwom.tm_malice", null, null, "TM_Malice", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10670, "k_mbomb_heavy", "rwom.tm_minibomb", null, null, "TM_MiniBomb", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10671, "k_mbomb_wide", "rwom.tm_minibomb", null, null, "TM_MiniBomb", radiusFactor: 1.28f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10672, "k_mbomb_wild", "rwom.tm_minibomb", null, null, "TM_MiniBomb", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10673, "k_cchg_heavy", "rwom.tm_clearingcharge", null, null, "TM_ClearingCharge", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10674, "k_cchg_wide", "rwom.tm_clearingcharge", null, null, "TM_ClearingCharge", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10675, "k_cchg_wild", "rwom.tm_clearingcharge", null, null, "TM_ClearingCharge", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10676, "k_ichg_scorch", "rwom.tm_ignitioncharge", null, null, "TM_IgnitionCharge", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10677, "k_ichg_wide", "rwom.tm_ignitioncharge", null, null, "TM_IgnitionCharge", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10678, "k_ichg_wild", "rwom.tm_ignitioncharge", null, null, "TM_IgnitionCharge", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10679, "k_fchg_heavy", "rwom.tm_flashcharge", null, null, "TM_FlashCharge", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10680, "k_fchg_wide", "rwom.tm_flashcharge", null, null, "TM_FlashCharge", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10681, "k_fchg_wild", "rwom.tm_flashcharge", null, null, "TM_FlashCharge", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10682, "k_empchg_heavy", "rwom.tm_empcharge", null, null, "TM_EMPCharge", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10683, "k_empchg_wide", "rwom.tm_empcharge", null, null, "TM_EMPCharge", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10684, "k_empchg_wild", "rwom.tm_empcharge", null, null, "TM_EMPCharge", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10685, "k_siege_heavy", "rwom.tm_siegeexplosive", null, null, "TM_SiegeExplosive", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10686, "k_siege_wide", "rwom.tm_siegeexplosive", null, null, "TM_SiegeExplosive", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10687, "k_siege_wild", "rwom.tm_siegeexplosive", null, null, "TM_SiegeExplosive", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(10688, "k_cbomb_heavy", "rwom.tm_carpetbomb", null, null, "TM_CarpetBomb", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10689, "k_cbomb_wide", "rwom.tm_carpetbomb", null, null, "TM_CarpetBomb", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10690, "k_cbomb_wild", "rwom.tm_carpetbomb", null, null, "TM_CarpetBomb", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 1.00f, aetherBurstStrength: 0.85f),

            new(10691, "k_somnol_deep", "rwom.tm_somnolence", null, null, "TM_Somnolence", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10692, "k_somnol_swift", "rwom.tm_somnolence", null, null, "TM_Somnolence", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10693, "k_somnol_void", "rwom.tm_somnolence", null, null, "TM_Somnolence", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10694, "k_dement_deep", "rwom.tm_dementia", null, null, "TM_Dementia", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10695, "k_dement_swift", "rwom.tm_dementia", null, null, "TM_Dementia", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10696, "k_dement_void", "rwom.tm_dementia", null, null, "TM_Dementia", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10697, "k_pshape_frugal", "rwom.tm_physicalshapeshift", null, null, "TM_PhysicalShapeshift", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10698, "k_pshape_swift", "rwom.tm_physicalshapeshift", null, null, "TM_PhysicalShapeshift", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10699, "k_pshape_wild", "rwom.tm_physicalshapeshift", null, null, "TM_PhysicalShapeshift", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(10700, "k_antid_frugal", "rwom.tm_antidepressants", null, null, "TM_Antidepressants", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10701, "k_antid_swift", "rwom.tm_antidepressants", null, null, "TM_Antidepressants", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10702, "k_antid_anima", "rwom.tm_antidepressants", null, null, "TM_Antidepressants", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10703, "k_tpills_frugal", "rwom.tm_thermopills", null, null, "TM_ThermoPills", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10704, "k_tpills_swift", "rwom.tm_thermopills", null, null, "TM_ThermoPills", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10705, "k_tpills_anima", "rwom.tm_thermopills", null, null, "TM_ThermoPills", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10706, "k_iai_keen", "rwom.tm_iai", null, null, "TM_Iai", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10707, "k_iai_swift", "rwom.tm_iai", null, null, "TM_Iai", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10708, "k_iai_gale", "rwom.tm_iai", null, null, "TM_Iai", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10709, "k_bshot_frugal", "rwom.tm_boostershot", null, null, "TM_BoosterShot", staminaRefund: 0.18f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10710, "k_bshot_swift", "rwom.tm_boostershot", null, null, "TM_BoosterShot", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10711, "k_bshot_ley", "rwom.tm_boostershot", null, null, "TM_BoosterShot", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10712, "k_btrans_frugal", "rwom.tm_bloodtransfusion", null, null, "TM_BloodTransfusion", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10713, "k_btrans_swift", "rwom.tm_bloodtransfusion", null, null, "TM_BloodTransfusion", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10714, "k_btrans_anima", "rwom.tm_bloodtransfusion", null, null, "TM_BloodTransfusion", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10715, "k_atox_frugal", "rwom.tm_antitoxin", null, null, "TM_Antitoxin", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10716, "k_atox_swift", "rwom.tm_antitoxin", null, null, "TM_Antitoxin", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10717, "k_atox_anima", "rwom.tm_antitoxin", null, null, "TM_Antitoxin", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10718, "k_bgren_heavy", "rwom.tm_backupgrenade", null, null, "TM_BackupGrenade", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10719, "k_bgren_wide", "rwom.tm_backupgrenade", null, null, "TM_BackupGrenade", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10720, "k_bgren_wild", "rwom.tm_backupgrenade", null, null, "TM_BackupGrenade", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10721, "k_empb_heavy", "rwom.tm_empbomb", null, null, "TM_EMPBomb", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10722, "k_empb_wide", "rwom.tm_empbomb", null, null, "TM_EMPBomb", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10723, "k_empb_wild", "rwom.tm_empbomb", null, null, "TM_EMPBomb", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10724, "k_ssatch_wide", "rwom.tm_smokesatchel", null, null, "TM_SmokeSatchel", radiusFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10725, "k_ssatch_swift", "rwom.tm_smokesatchel", null, null, "TM_SmokeSatchel", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10726, "k_ssatch_anima", "rwom.tm_smokesatchel", null, null, "TM_SmokeSatchel", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10727, "k_rejuv_frugal", "rwom.tm_rejuvenation", null, null, "TM_Rejuvenation", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10728, "k_rejuv_swift", "rwom.tm_rejuvenation", null, null, "TM_Rejuvenation", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10729, "k_rejuv_anima", "rwom.tm_rejuvenation", null, null, "TM_Rejuvenation", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(10730, "k_serenm_calm", "rwom.tm_serenity", null, null, "TM_Serenity", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10731, "k_serenm_swift", "rwom.tm_serenity", null, null, "TM_Serenity", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10732, "k_serenm_anima", "rwom.tm_serenity", null, null, "TM_Serenity", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(10733, "k_glare_frugal", "rwom.tm_glare", null, null, "TM_Glare", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10734, "k_glare_swift", "rwom.tm_glare", null, null, "TM_Glare", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10735, "k_glare_void", "rwom.tm_glare", null, null, "TM_Glare", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10736, "k_tod_surge", "rwom.tm_touchofdeath", null, null, "TM_TouchOfDeath", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10737, "k_tod_swift", "rwom.tm_touchofdeath", null, null, "TM_TouchOfDeath", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10738, "k_tod_necro", "rwom.tm_touchofdeath", null, null, "TM_TouchOfDeath", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10739, "k_bers_frugal", "rwom.tm_berserk", null, null, "TM_Berserk", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10740, "k_bers_swift", "rwom.tm_berserk", null, null, "TM_Berserk", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10741, "k_bers_wild", "rwom.tm_berserk", null, null, "TM_Berserk", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(10742, "k_throb_frugal", "rwom.tm_thrillofbattle", null, null, "TM_ThrillOfBattle", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10743, "k_throb_swift", "rwom.tm_thrillofbattle", null, null, "TM_ThrillOfBattle", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10744, "k_throb_wild", "rwom.tm_thrillofbattle", null, null, "TM_ThrillOfBattle", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(10745, "k_rchg_frugal", "rwom.tm_recklesscharge", null, null, "TM_RecklessCharge", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10746, "k_rchg_swift", "rwom.tm_recklesscharge", null, null, "TM_RecklessCharge", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10747, "k_rchg_wild", "rwom.tm_recklesscharge", null, null, "TM_RecklessCharge", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(10748, "k_provk_frugal", "rwom.tm_provoke", null, null, "TM_Provoke", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10749, "k_provk_swift", "rwom.tm_provoke", null, null, "TM_Provoke", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10750, "k_provk_void", "rwom.tm_provoke", null, null, "TM_Provoke", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10751, "k_eleap_frugal", "rwom.tm_evasiveleap", null, null, "TM_EvasiveLeap", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10752, "k_eleap_swift", "rwom.tm_evasiveleap", null, null, "TM_EvasiveLeap", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10753, "k_eleap_gale", "rwom.tm_evasiveleap", null, null, "TM_EvasiveLeap", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10754, "k_haste_frugal", "rwom.tm_haste", null, null, "TM_Haste", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10755, "k_haste_swift", "rwom.tm_haste", null, null, "TM_Haste", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10756, "k_haste_wild", "rwom.tm_haste", null, null, "TM_Haste", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(10757, "k_faw_frugal", "rwom.tm_fireatwill", null, null, "TM_FireAtWill", staminaRefund: 0.18f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10758, "k_faw_swift", "rwom.tm_fireatwill", null, null, "TM_FireAtWill", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10759, "k_faw_wild", "rwom.tm_fireatwill", null, null, "TM_FireAtWill", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10760, "k_eincis_frugal", "rwom.tm_experimentalincision", null, null, "TM_ExperimentalIncision", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10761, "k_eincis_swift", "rwom.tm_experimentalincision", null, null, "TM_ExperimentalIncision", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10762, "k_eincis_necro", "rwom.tm_experimentalincision", null, null, "TM_ExperimentalIncision", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10763, "k_iinoc_frugal", "rwom.tm_involuntaryinoculation", null, null, "TM_InvoluntaryInoculation", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10764, "k_iinoc_swift", "rwom.tm_involuntaryinoculation", null, null, "TM_InvoluntaryInoculation", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10765, "k_iinoc_necro", "rwom.tm_involuntaryinoculation", null, null, "TM_InvoluntaryInoculation", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10766, "k_csurg_frugal", "rwom.tm_calloussurgery", null, null, "TM_CallousSurgery", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10767, "k_csurg_swift", "rwom.tm_calloussurgery", null, null, "TM_CallousSurgery", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10768, "k_csurg_anima", "rwom.tm_calloussurgery", null, null, "TM_CallousSurgery", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10769, "k_vtrans_frugal", "rwom.tm_viletransfusion", null, null, "TM_VileTransfusion", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10770, "k_vtrans_swift", "rwom.tm_viletransfusion", null, null, "TM_VileTransfusion", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10771, "k_vtrans_necro", "rwom.tm_viletransfusion", null, null, "TM_VileTransfusion", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10772, "k_blet_frugal", "rwom.tm_bloodletting", null, null, "TM_Bloodletting", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10773, "k_blet_swift", "rwom.tm_bloodletting", null, null, "TM_Bloodletting", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10774, "k_blet_necro", "rwom.tm_bloodletting", null, null, "TM_Bloodletting", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10775, "k_pknife_frugal", "rwom.tm_plagueknife", null, null, "TM_PlagueKnife", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10776, "k_pknife_swift", "rwom.tm_plagueknife", null, null, "TM_PlagueKnife", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10777, "k_pknife_necro", "rwom.tm_plagueknife", null, null, "TM_PlagueKnife", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10778, "k_gbutch_heavy", "rwom.tm_gleefulbutchery", null, null, "TM_GleefulButchery", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10779, "k_gbutch_swift", "rwom.tm_gleefulbutchery", null, null, "TM_GleefulButchery", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10780, "k_gbutch_necro", "rwom.tm_gleefulbutchery", null, null, "TM_GleefulButchery", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10781, "k_ffumes_frugal", "rwom.tm_fetidfumes", null, null, "TM_FetidFumes", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10782, "k_ffumes_swift", "rwom.tm_fetidfumes", null, null, "TM_FetidFumes", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10783, "k_ffumes_necro", "rwom.tm_fetidfumes", null, null, "TM_FetidFumes", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(10784, "k_pdisp_frugal", "rwom.tm_properdisposal", null, null, "TM_ProperDisposal", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10785, "k_pdisp_swift", "rwom.tm_properdisposal", null, null, "TM_ProperDisposal", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10786, "k_pdisp_wild", "rwom.tm_properdisposal", null, null, "TM_ProperDisposal", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10787, "k_psyb_firm", "rwom.tm_psychicbarrier", null, null, "TM_PsychicBarrier", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10788, "k_psyb_swift", "rwom.tm_psychicbarrier", null, null, "TM_PsychicBarrier", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10789, "k_psyb_void", "rwom.tm_psychicbarrier", null, null, "TM_PsychicBarrier", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10790, "k_dchg_frugal", "rwom.tm_deathscharge", null, null, "TM_DeathsCharge", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10791, "k_dchg_swift", "rwom.tm_deathscharge", null, null, "TM_DeathsCharge", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10792, "k_dchg_void", "rwom.tm_deathscharge", null, null, "TM_DeathsCharge", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(10793, "k_evisc_heavy", "rwom.tm_eviscerate", null, null, "TM_Eviscerate", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10794, "k_evisc_swift", "rwom.tm_eviscerate", null, null, "TM_Eviscerate", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10795, "k_evisc_void", "rwom.tm_eviscerate", null, null, "TM_Eviscerate", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10796, "k_cloak_frugal", "rwom.tm_cloakanddagger", null, null, "TM_CloakAndDagger", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10797, "k_cloak_swift", "rwom.tm_cloakanddagger", null, null, "TM_CloakAndDagger", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10798, "k_cloak_void", "rwom.tm_cloakanddagger", null, null, "TM_CloakAndDagger", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(10799, "k_ccloak_ease", "rwom.tm_cancelcloak", null, null, "TM_CancelCloak", staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10800, "k_ccloak_swift", "rwom.tm_cancelcloak", null, null, "TM_CancelCloak", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10801, "k_ccloak_void", "rwom.tm_cancelcloak", null, null, "TM_CancelCloak", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.35f, aetherBurstStrength: 0.55f, aetherAtCaster: true),

            new(10802, "k_intentb_frugal", "rwom.tm_intentb", null, null, "TM_IntentB", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10803, "k_intentb_swift", "rwom.tm_intentb", null, null, "TM_IntentB", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10804, "k_intentb_ley", "rwom.tm_intentb", null, null, "TM_IntentB", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(10805, "k_flowb_firm", "rwom.tm_flowb", null, null, "TM_FlowB", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10806, "k_flowb_swift", "rwom.tm_flowb", null, null, "TM_FlowB", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10807, "k_flowb_anima", "rwom.tm_flowb", null, null, "TM_FlowB", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(10808, "k_larcb_heavy", "rwom.tm_lunararcb", null, null, "TM_LunarArcB", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10809, "k_larcb_swift", "rwom.tm_lunararcb", null, null, "TM_LunarArcB", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10810, "k_larcb_gale", "rwom.tm_lunararcb", null, null, "TM_LunarArcB", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10811, "k_yukik_keen", "rwom.tm_yukikaze", null, null, "TM_Yukikaze", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10812, "k_yukik_swift", "rwom.tm_yukikaze", null, null, "TM_Yukikaze", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10813, "k_yukik_gale", "rwom.tm_yukikaze", null, null, "TM_Yukikaze", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10814, "k_temper_frugal", "rwom.tm_temperance", null, null, "TM_Temperance", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10815, "k_temper_swift", "rwom.tm_temperance", null, null, "TM_Temperance", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10816, "k_temper_anima", "rwom.tm_temperance", null, null, "TM_Temperance", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(10817, "k_bparry_firm", "rwom.tm_bladeparry", null, null, "TM_BladeParry", staminaRefund: 0.15f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10818, "k_bparry_swift", "rwom.tm_bladeparry", null, null, "TM_BladeParry", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10819, "k_bparry_gale", "rwom.tm_bladeparry", null, null, "TM_BladeParry", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(10820, "k_dtap_heavy", "rwom.tm_doubletap", null, null, "TM_DoubleTap", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10821, "k_dtap_swift", "rwom.tm_doubletap", null, null, "TM_DoubleTap", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10822, "k_dtap_void", "rwom.tm_doubletap", null, null, "TM_DoubleTap", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10823, "k_ishot_scorch", "rwom.tm_ignitionshot", null, null, "TM_IgnitionShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10824, "k_ishot_swift", "rwom.tm_ignitionshot", null, null, "TM_IgnitionShot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10825, "k_ishot_wild", "rwom.tm_ignitionshot", null, null, "TM_IgnitionShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10826, "k_fshot_chill", "rwom.tm_frostshot", null, null, "TM_FrostShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10827, "k_fshot_swift", "rwom.tm_frostshot", null, null, "TM_FrostShot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10828, "k_fshot_void", "rwom.tm_frostshot", null, null, "TM_FrostShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10829, "k_lshot_volt", "rwom.tm_lightningshot", null, null, "TM_LightningShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10830, "k_lshot_swift", "rwom.tm_lightningshot", null, null, "TM_LightningShot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10831, "k_lshot_wild", "rwom.tm_lightningshot", null, null, "TM_LightningShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10832, "k_lucsh_flare", "rwom.tm_lucentshot", null, null, "TM_LucentShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10833, "k_lucsh_wide", "rwom.tm_lucentshot", null, null, "TM_LucentShot", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10834, "k_lucsh_anima", "rwom.tm_lucentshot", null, null, "TM_LucentShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10835, "k_eent_heavy", "rwom.tm_explosiveentrance", null, null, "TM_ExplosiveEntrance", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10836, "k_eent_swift", "rwom.tm_explosiveentrance", null, null, "TM_ExplosiveEntrance", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10837, "k_eent_wild", "rwom.tm_explosiveentrance", null, null, "TM_ExplosiveEntrance", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10838, "k_bdrft_heavy", "rwom.tm_backdraft", null, null, "TM_Backdraft", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10839, "k_bdrft_wide", "rwom.tm_backdraft", null, null, "TM_Backdraft", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10840, "k_bdrft_wild", "rwom.tm_backdraft", null, null, "TM_Backdraft", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10841, "k_szone_heavy", "rwom.tm_strikezone", null, null, "TM_StrikeZone", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10842, "k_szone_wide", "rwom.tm_strikezone", null, null, "TM_StrikeZone", radiusFactor: 1.22f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10843, "k_szone_wild", "rwom.tm_strikezone", null, null, "TM_StrikeZone", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10844, "k_ibrek_heavy", "rwom.tm_infernobreaker", null, null, "TM_InfernoBreaker", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10845, "k_ibrek_wide", "rwom.tm_infernobreaker", null, null, "TM_InfernoBreaker", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10846, "k_ibrek_wild", "rwom.tm_infernobreaker", null, null, "TM_InfernoBreaker", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10847, "k_redpt_heavy", "rwom.tm_redpoint", null, null, "TM_Redpoint", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10848, "k_redpt_wide", "rwom.tm_redpoint", null, null, "TM_Redpoint", radiusFactor: 1.20f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10849, "k_redpt_wild", "rwom.tm_redpoint", null, null, "TM_Redpoint", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10850, "k_bchgr_heavy", "rwom.tm_blitzcharge", null, null, "TM_BlitzCharge", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10851, "k_bchgr_wide", "rwom.tm_blitzcharge", null, null, "TM_BlitzCharge", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10852, "k_bchgr_wild", "rwom.tm_blitzcharge", null, null, "TM_BlitzCharge", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(10853, "k_bshld_firm", "rwom.tm_blastshield", null, null, "TM_BlastShield", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10854, "k_bshld_swift", "rwom.tm_blastshield", null, null, "TM_BlastShield", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10855, "k_bshld_wild", "rwom.tm_blastshield", null, null, "TM_BlastShield", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(10856, "k_qilin_frugal", "rwom.tm_qilinstance", null, null, "TM_QilinStance", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10857, "k_qilin_swift", "rwom.tm_qilinstance", null, null, "TM_QilinStance", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10858, "k_qilin_anima", "rwom.tm_qilinstance", null, null, "TM_QilinStance", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(10859, "k_turtle_firm", "rwom.tm_turtlestance", null, null, "TM_TurtleStance", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10860, "k_turtle_swift", "rwom.tm_turtlestance", null, null, "TM_TurtleStance", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10861, "k_turtle_anima", "rwom.tm_turtlestance", null, null, "TM_TurtleStance", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(10862, "k_phoen_frugal", "rwom.tm_phoenixstance", null, null, "TM_PhoenixStance", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10863, "k_phoen_swift", "rwom.tm_phoenixstance", null, null, "TM_PhoenixStance", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10864, "k_phoen_wild", "rwom.tm_phoenixstance", null, null, "TM_PhoenixStance", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(10865, "k_drags_firm", "rwom.tm_dragonstance", null, null, "TM_DragonStance", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10866, "k_drags_swift", "rwom.tm_dragonstance", null, null, "TM_DragonStance", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10867, "k_drags_void", "rwom.tm_dragonstance", null, null, "TM_DragonStance", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(10868, "k_ascst_frugal", "rwom.tm_ascendedstance", null, null, "TM_AscendedStance", staminaRefund: 0.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10869, "k_ascst_swift", "rwom.tm_ascendedstance", null, null, "TM_AscendedStance", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10870, "k_ascst_anima", "rwom.tm_ascendedstance", null, null, "TM_AscendedStance", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 1.00f, aetherBurstStrength: 0.85f, aetherAtCaster: true),

            new(10871, "k_cstnc_ease", "rwom.tm_cancelstance", null, null, "TM_CancelStance", staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10872, "k_cstnc_swift", "rwom.tm_cancelstance", null, null, "TM_CancelStance", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10873, "k_cstnc_anima", "rwom.tm_cancelstance", null, null, "TM_CancelStance", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.35f, aetherBurstStrength: 0.55f, aetherAtCaster: true),

            new(10874, "k_scan_frugal", "rwom.tm_scan", null, null, "TM_Scan", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10875, "k_scan_swift", "rwom.tm_scan", null, null, "TM_Scan", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10876, "k_scan_void", "rwom.tm_scan", null, null, "TM_Scan", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10877, "k_hwater_wide", "rwom.tm_hydratedwater", null, null, "TM_HydratedWater", radiusFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10878, "k_hwater_swift", "rwom.tm_hydratedwater", null, null, "TM_HydratedWater", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10879, "k_hwater_anima", "rwom.tm_hydratedwater", null, null, "TM_HydratedWater", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10880, "k_psand_wide", "rwom.tm_pocketsand", null, null, "TM_PocketSand", radiusFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10881, "k_psand_swift", "rwom.tm_pocketsand", null, null, "TM_PocketSand", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10882, "k_psand_wild", "rwom.tm_pocketsand", null, null, "TM_PocketSand", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10883, "k_sbatt_frugal", "rwom.tm_sparebatteries", null, null, "TM_SpareBatteries", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10884, "k_sbatt_swift", "rwom.tm_sparebatteries", null, null, "TM_SpareBatteries", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10885, "k_sbatt_wild", "rwom.tm_sparebatteries", null, null, "TM_SpareBatteries", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10886, "k_ohlight_wide", "rwom.tm_oldheadlight", null, null, "TM_OldHeadlight", radiusFactor: 1.20f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10887, "k_ohlight_swift", "rwom.tm_oldheadlight", null, null, "TM_OldHeadlight", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10888, "k_ohlight_anima", "rwom.tm_oldheadlight", null, null, "TM_OldHeadlight", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(10889, "k_aspan_frugal", "rwom.tm_autospanner", null, null, "TM_AutoSpanner", staminaRefund: 0.18f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10890, "k_aspan_swift", "rwom.tm_autospanner", null, null, "TM_AutoSpanner", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10891, "k_aspan_anima", "rwom.tm_autospanner", null, null, "TM_AutoSpanner", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10892, "k_mamul_frugal", "rwom.tm_mysteriousamulet", null, null, "TM_MysteriousAmulet", staminaRefund: 0.20f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10893, "k_mamul_swift", "rwom.tm_mysteriousamulet", null, null, "TM_MysteriousAmulet", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10894, "k_mamul_ley", "rwom.tm_mysteriousamulet", null, null, "TM_MysteriousAmulet", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, leyThreshold: 0.60f, leyStaminaRefund: 0.15f),

            new(10895, "k_dkit_frugal", "rwom.tm_disguisekit", null, null, "TM_DisguiseKit", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10896, "k_dkit_swift", "rwom.tm_disguisekit", null, null, "TM_DisguiseKit", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10897, "k_dkit_void", "rwom.tm_disguisekit", null, null, "TM_DisguiseKit", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(10898, "k_sbombs_heavy", "rwom.tm_stickybombs", null, null, "TM_StickyBombs", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10899, "k_sbombs_wide", "rwom.tm_stickybombs", null, null, "TM_StickyBombs", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10900, "k_sbombs_wild", "rwom.tm_stickybombs", null, null, "TM_StickyBombs", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10901, "k_c45_heavy", "rwom.tm_c45explosives", null, null, "TM_C45Explosives", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10902, "k_c45_wide", "rwom.tm_c45explosives", null, null, "TM_C45Explosives", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10903, "k_c45_wild", "rwom.tm_c45explosives", null, null, "TM_C45Explosives", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.90f, aetherBurstStrength: 0.80f),

            new(10904, "k_tchg_heavy", "rwom.tm_timedcharge", null, null, "TM_TimedCharge", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10905, "k_tchg_wide", "rwom.tm_timedcharge", null, null, "TM_TimedCharge", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10906, "k_tchg_wild", "rwom.tm_timedcharge", null, null, "TM_TimedCharge", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(10907, "k_fbang_heavy", "rwom.tm_flashbang", null, null, "TM_Flashbang", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10908, "k_fbang_wide", "rwom.tm_flashbang", null, null, "TM_Flashbang", radiusFactor: 1.20f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10909, "k_fbang_wild", "rwom.tm_flashbang", null, null, "TM_Flashbang", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(10910, "k_cdev_frugal", "rwom.tm_cloakingdevice", null, null, "TM_CloakingDevice", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10911, "k_cdev_swift", "rwom.tm_cloakingdevice", null, null, "TM_CloakingDevice", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10912, "k_cdev_void", "rwom.tm_cloakingdevice", null, null, "TM_CloakingDevice", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10913, "k_buheat_frugal", "rwom.tm_bangedupheater", null, null, "TM_BangedUpHeater", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10914, "k_buheat_swift", "rwom.tm_bangedupheater", null, null, "TM_BangedUpHeater", staminaCostFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10915, "k_buheat_wild", "rwom.tm_bangedupheater", null, null, "TM_BangedUpHeater", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10916, "k_rustac_frugal", "rwom.tm_rustyacunit", null, null, "TM_RustyACUnit", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10917, "k_rustac_swift", "rwom.tm_rustyacunit", null, null, "TM_RustyACUnit", staminaCostFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10918, "k_rustac_anima", "rwom.tm_rustyacunit", null, null, "TM_RustyACUnit", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10919, "k_flamp_frugal", "rwom.tm_floatinglamp", null, null, "TM_FloatingLamp", staminaRefund: 0.04f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10920, "k_flamp_swift", "rwom.tm_floatinglamp", null, null, "TM_FloatingLamp", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10921, "k_flamp_anima", "rwom.tm_floatinglamp", null, null, "TM_FloatingLamp", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.40f, aetherBurstStrength: 0.58f),

            new(10922, "k_pext_wide", "rwom.tm_pocketextinguisher", null, null, "TM_PocketExtinguisher", radiusFactor: 1.22f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10923, "k_pext_swift", "rwom.tm_pocketextinguisher", null, null, "TM_PocketExtinguisher", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10924, "k_pext_anima", "rwom.tm_pocketextinguisher", null, null, "TM_PocketExtinguisher", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10925, "k_gmagn_frugal", "rwom.tm_giantmagnifyingglass", null, null, "TM_GiantMagnifyingGlass", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10926, "k_gmagn_swift", "rwom.tm_giantmagnifyingglass", null, null, "TM_GiantMagnifyingGlass", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10927, "k_gmagn_wild", "rwom.tm_giantmagnifyingglass", null, null, "TM_GiantMagnifyingGlass", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10928, "k_sgram_tune", "rwom.tm_scratchygramophone", null, null, "TM_ScratchyGramophone", staminaRefund: 0.04f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10929, "k_sgram_swift", "rwom.tm_scratchygramophone", null, null, "TM_ScratchyGramophone", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10930, "k_sgram_anima", "rwom.tm_scratchygramophone", null, null, "TM_ScratchyGramophone", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.40f, aetherBurstStrength: 0.58f),

            new(10931, "k_bwatch_frugal", "rwom.tm_brokenstopwatch", null, null, "TM_BrokenStopwatch", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10932, "k_bwatch_swift", "rwom.tm_brokenstopwatch", null, null, "TM_BrokenStopwatch", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10933, "k_bwatch_ley", "rwom.tm_brokenstopwatch", null, null, "TM_BrokenStopwatch", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10934, "k_rboots_frugal", "rwom.tm_rocketboots", null, null, "TM_RocketBoots", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10935, "k_rboots_swift", "rwom.tm_rocketboots", null, null, "TM_RocketBoots", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10936, "k_rboots_wild", "rwom.tm_rocketboots", null, null, "TM_RocketBoots", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10937, "k_dgog_frugal", "rwom.tm_disposablegoggles", null, null, "TM_DisposableGoggles", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10938, "k_dgog_swift", "rwom.tm_disposablegoggles", null, null, "TM_DisposableGoggles", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10939, "k_dgog_ley", "rwom.tm_disposablegoggles", null, null, "TM_DisposableGoggles", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10940, "k_djudg_heavy", "rwom.tm_deathsjudgment", null, null, "TM_DeathsJudgment", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10941, "k_djudg_swift", "rwom.tm_deathsjudgment", null, null, "TM_DeathsJudgment", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10942, "k_djudg_void", "rwom.tm_deathsjudgment", null, null, "TM_DeathsJudgment", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10943, "k_hpier_heavy", "rwom.tm_heartpiercer", null, null, "TM_Heartpiercer", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10944, "k_hpier_swift", "rwom.tm_heartpiercer", null, null, "TM_Heartpiercer", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10945, "k_hpier_void", "rwom.tm_heartpiercer", null, null, "TM_Heartpiercer", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10946, "k_stimsh_frugal", "rwom.tm_stimshot", null, null, "TM_StimShot", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10947, "k_stimsh_swift", "rwom.tm_stimshot", null, null, "TM_StimShot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10948, "k_stimsh_anima", "rwom.tm_stimshot", null, null, "TM_StimShot", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10949, "k_iwall_frugal", "rwom.tm_inflatablewall", null, null, "TM_InflatableWall", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10950, "k_iwall_swift", "rwom.tm_inflatablewall", null, null, "TM_InflatableWall", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10951, "k_iwall_anima", "rwom.tm_inflatablewall", null, null, "TM_InflatableWall", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10952, "k_bbram_wide", "rwom.tm_biotechbrambles", null, null, "TM_BiotechBrambles", radiusFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10953, "k_bbram_swift", "rwom.tm_biotechbrambles", null, null, "TM_BiotechBrambles", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10954, "k_bbram_anima", "rwom.tm_biotechbrambles", null, null, "TM_BiotechBrambles", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10955, "k_jpack_frugal", "rwom.tm_jetpack", null, null, "TM_Jetpack", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10956, "k_jpack_swift", "rwom.tm_jetpack", null, null, "TM_Jetpack", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10957, "k_jpack_wild", "rwom.tm_jetpack", null, null, "TM_Jetpack", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10958, "k_spbat_frugal", "rwom.tm_sparebattery", null, null, "TM_SpareBattery", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10959, "k_spbat_swift", "rwom.tm_sparebattery", null, null, "TM_SpareBattery", staminaCostFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10960, "k_spbat_wild", "rwom.tm_sparebattery", null, null, "TM_SpareBattery", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10961, "k_hsnow_frugal", "rwom.tm_haywiresnowmaker", null, null, "TM_HaywireSnowmaker", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10962, "k_hsnow_swift", "rwom.tm_haywiresnowmaker", null, null, "TM_HaywireSnowmaker", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10963, "k_hsnow_void", "rwom.tm_haywiresnowmaker", null, null, "TM_HaywireSnowmaker", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10964, "k_gmag_frugal", "rwom.tm_giantmagnet", null, null, "TM_GiantMagnet", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10965, "k_gmag_swift", "rwom.tm_giantmagnet", null, null, "TM_GiantMagnet", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10966, "k_gmag_wild", "rwom.tm_giantmagnet", null, null, "TM_GiantMagnet", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10967, "k_taser_volt", "rwom.tm_taser", null, null, "TM_Taser", damageFactor: 1.40f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10968, "k_taser_swift", "rwom.tm_taser", null, null, "TM_Taser", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10969, "k_taser_wild", "rwom.tm_taser", null, null, "TM_Taser", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10970, "k_dburst_frugal", "rwom.tm_disruptingburst", null, null, "TM_DisruptingBurst", staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10971, "k_dburst_swift", "rwom.tm_disruptingburst", null, null, "TM_DisruptingBurst", staminaCostFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10972, "k_dburst_void", "rwom.tm_disruptingburst", null, null, "TM_DisruptingBurst", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(10973, "k_chan_frugal", "rwom.tm_channeling", null, null, "TM_Channeling", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10974, "k_chan_swift", "rwom.tm_channeling", null, null, "TM_Channeling", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10975, "k_chan_ley", "rwom.tm_channeling", null, null, "TM_Channeling", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true, leyThreshold: 0.60f, leyStaminaRefund: 0.12f),

            new(10976, "k_coupe_keen", "rwom.tm_coupe", null, null, "TM_Coupe", damageFactor: 1.35f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10977, "k_coupe_swift", "rwom.tm_coupe", null, null, "TM_Coupe", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10978, "k_coupe_void", "rwom.tm_coupe", null, null, "TM_Coupe", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10979, "k_fleche_keen", "rwom.tm_fleche", null, null, "TM_Fleche", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10980, "k_fleche_swift", "rwom.tm_fleche", null, null, "TM_Fleche", staminaCostFactor: 0.78f, cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10981, "k_fleche_gale", "rwom.tm_fleche", null, null, "TM_Fleche", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(10982, "k_engage_keen", "rwom.tm_engagement", null, null, "TM_Engagement", damageFactor: 1.35f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10983, "k_engage_swift", "rwom.tm_engagement", null, null, "TM_Engagement", staminaCostFactor: 0.78f, cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10984, "k_engage_gale", "rwom.tm_engagement", null, null, "TM_Engagement", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            // === Kure Might F2 (120..229 = 110 powers = 330 choices: 10985..11314) ===
            new(10985, "k_parry_firm", "rwom.tm_parryingstance", null, null, "TM_ParryingStance", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10986, "k_parry_swift", "rwom.tm_parryingstance", null, null, "TM_ParryingStance", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10987, "k_parry_gale", "rwom.tm_parryingstance", null, null, "TM_ParryingStance", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(10988, "k_garr_heavy", "rwom.tm_garrote", null, null, "TM_Garrote", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10989, "k_garr_swift", "rwom.tm_garrote", null, null, "TM_Garrote", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10990, "k_garr_void", "rwom.tm_garrote", null, null, "TM_Garrote", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10991, "k_jagg_heavy", "rwom.tm_jaggedstrike", null, null, "TM_JaggedStrike", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10992, "k_jagg_swift", "rwom.tm_jaggedstrike", null, null, "TM_JaggedStrike", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10993, "k_jagg_necro", "rwom.tm_jaggedstrike", null, null, "TM_JaggedStrike", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(10994, "k_venom_heavy", "rwom.tm_venomstrike", null, null, "TM_VenomStrike", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10995, "k_venom_swift", "rwom.tm_venomstrike", null, null, "TM_VenomStrike", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10996, "k_venom_necro", "rwom.tm_venomstrike", null, null, "TM_VenomStrike", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(10997, "k_chst_heavy", "rwom.tm_chainstrike", null, null, "TM_ChainStrike", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(10998, "k_chst_swift", "rwom.tm_chainstrike", null, null, "TM_ChainStrike", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(10999, "k_chst_wild", "rwom.tm_chainstrike", null, null, "TM_ChainStrike", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11000, "k_chdsh_frugal", "rwom.tm_chaindash", null, null, "TM_ChainDash", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11001, "k_chdsh_swift", "rwom.tm_chaindash", null, null, "TM_ChainDash", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11002, "k_chdsh_gale", "rwom.tm_chaindash", null, null, "TM_ChainDash", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11003, "k_chcl_frugal", "rwom.tm_chainclimb", null, null, "TM_ChainClimb", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11004, "k_chcl_swift", "rwom.tm_chainclimb", null, null, "TM_ChainClimb", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11005, "k_chcl_gale", "rwom.tm_chainclimb", null, null, "TM_ChainClimb", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11006, "k_chjl_heavy", "rwom.tm_chainjail", null, null, "TM_ChainJail", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11007, "k_chjl_swift", "rwom.tm_chainjail", null, null, "TM_ChainJail", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11008, "k_chjl_void", "rwom.tm_chainjail", null, null, "TM_ChainJail", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11009, "k_cond_heavy", "rwom.tm_condemn", null, null, "TM_Condemn", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11010, "k_cond_swift", "rwom.tm_condemn", null, null, "TM_Condemn", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11011, "k_cond_void", "rwom.tm_condemn", null, null, "TM_Condemn", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11012, "k_chfl_heavy", "rwom.tm_chainflurry", null, null, "TM_ChainFlurry", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11013, "k_chfl_swift", "rwom.tm_chainflurry", null, null, "TM_ChainFlurry", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11014, "k_chfl_wild", "rwom.tm_chainflurry", null, null, "TM_ChainFlurry", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11015, "k_chwd_firm", "rwom.tm_chainward", null, null, "TM_ChainWard", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11016, "k_chwd_swift", "rwom.tm_chainward", null, null, "TM_ChainWard", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11017, "k_chwd_anima", "rwom.tm_chainward", null, null, "TM_ChainWard", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11018, "k_mgelw_frugal", "rwom.tm_medigelw", null, null, "TM_MedigelW", staminaRefund: 0.16f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11019, "k_mgelw_swift", "rwom.tm_medigelw", null, null, "TM_MedigelW", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11020, "k_mgelw_anima", "rwom.tm_medigelw", null, null, "TM_MedigelW", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11021, "k_cdpw_frugal", "rwom.tm_combatdrugpainw", null, null, "TM_CombatDrugPainW", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11022, "k_cdpw_swift", "rwom.tm_combatdrugpainw", null, null, "TM_CombatDrugPainW", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11023, "k_cdpw_anima", "rwom.tm_combatdrugpainw", null, null, "TM_CombatDrugPainW", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11024, "k_tpilw_frugal", "rwom.tm_thermopillsw", null, null, "TM_ThermoPillsW", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11025, "k_tpilw_swift", "rwom.tm_thermopillsw", null, null, "TM_ThermoPillsW", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11026, "k_tpilw_anima", "rwom.tm_thermopillsw", null, null, "TM_ThermoPillsW", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11027, "k_cdevw_frugal", "rwom.tm_cloakingdevicew", null, null, "TM_CloakingDeviceW", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11028, "k_cdevw_swift", "rwom.tm_cloakingdevicew", null, null, "TM_CloakingDeviceW", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11029, "k_cdevw_void", "rwom.tm_cloakingdevicew", null, null, "TM_CloakingDeviceW", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11030, "k_rexp_heavy", "rwom.tm_remoteexplosive", null, null, "TM_RemoteExplosive", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11031, "k_rexp_wide", "rwom.tm_remoteexplosive", null, null, "TM_RemoteExplosive", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11032, "k_rexp_wild", "rwom.tm_remoteexplosive", null, null, "TM_RemoteExplosive", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11033, "k_ftrap_heavy", "rwom.tm_flashtrap", null, null, "TM_FlashTrap", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11034, "k_ftrap_wide", "rwom.tm_flashtrap", null, null, "TM_FlashTrap", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11035, "k_ftrap_wild", "rwom.tm_flashtrap", null, null, "TM_FlashTrap", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11036, "k_etrap_frugal", "rwom.tm_explosivetrap", null, null, "TM_ExplosiveTrap", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11037, "k_etrap_swift", "rwom.tm_explosivetrap", null, null, "TM_ExplosiveTrap", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11038, "k_etrap_wild", "rwom.tm_explosivetrap", null, null, "TM_ExplosiveTrap", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11039, "k_fltrp_frugal", "rwom.tm_flametrap", null, null, "TM_FlameTrap", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11040, "k_fltrp_swift", "rwom.tm_flametrap", null, null, "TM_FlameTrap", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11041, "k_fltrp_wild", "rwom.tm_flametrap", null, null, "TM_FlameTrap", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11042, "k_strp_frugal", "rwom.tm_stuntrap", null, null, "TM_StunTrap", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11043, "k_strp_swift", "rwom.tm_stuntrap", null, null, "TM_StunTrap", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11044, "k_strp_wild", "rwom.tm_stuntrap", null, null, "TM_StunTrap", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11045, "k_mnmine_frugal", "rwom.tm_minimine", null, null, "TM_MiniMine", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11046, "k_mnmine_swift", "rwom.tm_minimine", null, null, "TM_MiniMine", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11047, "k_mnmine_wild", "rwom.tm_minimine", null, null, "TM_MiniMine", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11048, "k_ghook_frugal", "rwom.tm_grapplinghook", null, null, "TM_GrapplingHook", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11049, "k_ghook_swift", "rwom.tm_grapplinghook", null, null, "TM_GrapplingHook", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11050, "k_ghook_gale", "rwom.tm_grapplinghook", null, null, "TM_GrapplingHook", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11051, "k_assas_heavy", "rwom.tm_assassinate", null, null, "TM_Assassinate", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11052, "k_assas_swift", "rwom.tm_assassinate", null, null, "TM_Assassinate", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11053, "k_assas_void", "rwom.tm_assassinate", null, null, "TM_Assassinate", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11054, "k_clarn_frugal", "rwom.tm_clarioncall", null, null, "TM_ClarionCall", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11055, "k_clarn_swift", "rwom.tm_clarioncall", null, null, "TM_ClarionCall", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11056, "k_clarn_anima", "rwom.tm_clarioncall", null, null, "TM_ClarionCall", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11057, "k_barba_heavy", "rwom.tm_barbedarrow", null, null, "TM_BarbedArrow", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11058, "k_barba_swift", "rwom.tm_barbedarrow", null, null, "TM_BarbedArrow", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11059, "k_barba_necro", "rwom.tm_barbedarrow", null, null, "TM_BarbedArrow", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11060, "k_poisa_heavy", "rwom.tm_poisonarrow", null, null, "TM_PoisonArrow", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11061, "k_poisa_swift", "rwom.tm_poisonarrow", null, null, "TM_PoisonArrow", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11062, "k_poisa_necro", "rwom.tm_poisonarrow", null, null, "TM_PoisonArrow", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11063, "k_firea_scorch", "rwom.tm_firearrow", null, null, "TM_FireArrow", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11064, "k_firea_swift", "rwom.tm_firearrow", null, null, "TM_FireArrow", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11065, "k_firea_wild", "rwom.tm_firearrow", null, null, "TM_FireArrow", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11066, "k_arca_heavy", "rwom.tm_arcingarrow", null, null, "TM_ArcingArrow", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11067, "k_arca_swift", "rwom.tm_arcingarrow", null, null, "TM_ArcingArrow", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11068, "k_arca_wild", "rwom.tm_arcingarrow", null, null, "TM_ArcingArrow", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11069, "k_cgas_heavy", "rwom.tm_chokinggas", null, null, "TM_ChokingGas", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11070, "k_cgas_wide", "rwom.tm_chokinggas", null, null, "TM_ChokingGas", radiusFactor: 1.28f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11071, "k_cgas_necro", "rwom.tm_chokinggas", null, null, "TM_ChokingGas", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11072, "k_needl_heavy", "rwom.tm_needlingshot", null, null, "TM_NeedlingShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11073, "k_needl_swift", "rwom.tm_needlingshot", null, null, "TM_NeedlingShot", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11074, "k_needl_void", "rwom.tm_needlingshot", null, null, "TM_NeedlingShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11075, "k_calld_heavy", "rwom.tm_calledshot", null, null, "TM_CalledShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11076, "k_calld_swift", "rwom.tm_calledshot", null, null, "TM_CalledShot", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11077, "k_calld_ley", "rwom.tm_calledshot", null, null, "TM_CalledShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11078, "k_cripp_heavy", "rwom.tm_cripplingshot", null, null, "TM_CripplingShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11079, "k_cripp_swift", "rwom.tm_cripplingshot", null, null, "TM_CripplingShot", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11080, "k_cripp_void", "rwom.tm_cripplingshot", null, null, "TM_CripplingShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11081, "k_qshot_heavy", "rwom.tm_quickshot", null, null, "TM_QuickShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11082, "k_qshot_swift", "rwom.tm_quickshot", null, null, "TM_QuickShot", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11083, "k_qshot_gale", "rwom.tm_quickshot", null, null, "TM_QuickShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11084, "k_mshot_heavy", "rwom.tm_multishot", null, null, "TM_Multishot", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11085, "k_mshot_swift", "rwom.tm_multishot", null, null, "TM_Multishot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11086, "k_mshot_gale", "rwom.tm_multishot", null, null, "TM_Multishot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11087, "k_barrg_heavy", "rwom.tm_barrage", null, null, "TM_Barrage", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11088, "k_barrg_swift", "rwom.tm_barrage", null, null, "TM_Barrage", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11089, "k_barrg_gale", "rwom.tm_barrage", null, null, "TM_Barrage", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11090, "k_garrw_frugal", "rwom.tm_grapplearrow", null, null, "TM_GrappleArrow", staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11091, "k_garrw_swift", "rwom.tm_grapplearrow", null, null, "TM_GrappleArrow", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11092, "k_garrw_gale", "rwom.tm_grapplearrow", null, null, "TM_GrappleArrow", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11093, "k_mvow_frugal", "rwom.tm_marksmansvow", null, null, "TM_MarksmansVow", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11094, "k_mvow_swift", "rwom.tm_marksmansvow", null, null, "TM_MarksmansVow", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11095, "k_mvow_ley", "rwom.tm_marksmansvow", null, null, "TM_MarksmansVow", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11096, "k_thwak_heavy", "rwom.tm_thwack", null, null, "TM_Thwack", damageFactor: 1.50f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11097, "k_thwak_swift", "rwom.tm_thwack", null, null, "TM_Thwack", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11098, "k_thwak_wild", "rwom.tm_thwack", null, null, "TM_Thwack", damageFactor: 1.20f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.40f, aetherBurstStrength: 0.58f),

            new(11099, "k_tstep_heavy", "rwom.tm_tentativestep", null, null, "TM_TentativeStep", damageFactor: 1.50f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11100, "k_tstep_swift", "rwom.tm_tentativestep", null, null, "TM_TentativeStep", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11101, "k_tstep_gale", "rwom.tm_tentativestep", null, null, "TM_TentativeStep", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.40f, aetherBurstStrength: 0.58f),

            new(11102, "k_ptoss_heavy", "rwom.tm_pebbletoss", null, null, "TM_PebbleToss", damageFactor: 1.50f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11103, "k_ptoss_swift", "rwom.tm_pebbletoss", null, null, "TM_PebbleToss", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11104, "k_ptoss_wild", "rwom.tm_pebbletoss", null, null, "TM_PebbleToss", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.40f, aetherBurstStrength: 0.58f),

            new(11105, "k_kword_frugal", "rwom.tm_kindwords", null, null, "TM_KindWords", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11106, "k_kword_swift", "rwom.tm_kindwords", null, null, "TM_KindWords", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11107, "k_kword_anima", "rwom.tm_kindwords", null, null, "TM_KindWords", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11108, "k_mword_frugal", "rwom.tm_meanwords", null, null, "TM_MeanWords", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11109, "k_mword_swift", "rwom.tm_meanwords", null, null, "TM_MeanWords", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11110, "k_mword_void", "rwom.tm_meanwords", null, null, "TM_MeanWords", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11111, "k_fpose_frugal", "rwom.tm_fetalpose", null, null, "TM_FetalPose", staminaRefund: 0.18f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11112, "k_fpose_swift", "rwom.tm_fetalpose", null, null, "TM_FetalPose", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11113, "k_fpose_anima", "rwom.tm_fetalpose", null, null, "TM_FetalPose", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11114, "k_tband_frugal", "rwom.tm_tinybandaid", null, null, "TM_TinyBandAid", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11115, "k_tband_swift", "rwom.tm_tinybandaid", null, null, "TM_TinyBandAid", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11116, "k_tband_anima", "rwom.tm_tinybandaid", null, null, "TM_TinyBandAid", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11117, "k_bblk_firm", "rwom.tm_brawlingblock", null, null, "TM_BrawlingBlock", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11118, "k_bblk_swift", "rwom.tm_brawlingblock", null, null, "TM_BrawlingBlock", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11119, "k_bblk_anima", "rwom.tm_brawlingblock", null, null, "TM_BrawlingBlock", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f, aetherAtCaster: true),

            new(11120, "k_jab_heavy", "rwom.tm_jab", null, null, "TM_Jab", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11121, "k_jab_swift", "rwom.tm_jab", null, null, "TM_Jab", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11122, "k_jab_wild", "rwom.tm_jab", null, null, "TM_Jab", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11123, "k_lhook_heavy", "rwom.tm_lefthook", null, null, "TM_LeftHook", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11124, "k_lhook_swift", "rwom.tm_lefthook", null, null, "TM_LeftHook", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11125, "k_lhook_wild", "rwom.tm_lefthook", null, null, "TM_LeftHook", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11126, "k_ucut_heavy", "rwom.tm_uppercut", null, null, "TM_Uppercut", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11127, "k_ucut_swift", "rwom.tm_uppercut", null, null, "TM_Uppercut", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11128, "k_ucut_wild", "rwom.tm_uppercut", null, null, "TM_Uppercut", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11129, "k_bslam_heavy", "rwom.tm_bodyslam", null, null, "TM_BodySlam", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11130, "k_bslam_swift", "rwom.tm_bodyslam", null, null, "TM_BodySlam", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11131, "k_bslam_wild", "rwom.tm_bodyslam", null, null, "TM_BodySlam", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11132, "k_hbutt_heavy", "rwom.tm_headbutt", null, null, "TM_Headbutt", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11133, "k_hbutt_swift", "rwom.tm_headbutt", null, null, "TM_Headbutt", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11134, "k_hbutt_wild", "rwom.tm_headbutt", null, null, "TM_Headbutt", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11135, "k_hmak_heavy", "rwom.tm_haymaker", null, null, "TM_Haymaker", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11136, "k_hmak_swift", "rwom.tm_haymaker", null, null, "TM_Haymaker", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11137, "k_hmak_wild", "rwom.tm_haymaker", null, null, "TM_Haymaker", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11138, "k_cblow_heavy", "rwom.tm_crushingblow", null, null, "TM_CrushingBlow", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11139, "k_cblow_swift", "rwom.tm_crushingblow", null, null, "TM_CrushingBlow", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11140, "k_cblow_void", "rwom.tm_crushingblow", null, null, "TM_CrushingBlow", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11141, "k_rthrw_heavy", "rwom.tm_rockthrow", null, null, "TM_RockThrow", damageFactor: 1.35f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11142, "k_rthrw_swift", "rwom.tm_rockthrow", null, null, "TM_RockThrow", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11143, "k_rthrw_wild", "rwom.tm_rockthrow", null, null, "TM_RockThrow", damageFactor: 1.15f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11144, "k_spnch_heavy", "rwom.tm_suckerpunch", null, null, "TM_SuckerPunch", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11145, "k_spnch_swift", "rwom.tm_suckerpunch", null, null, "TM_SuckerPunch", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11146, "k_spnch_void", "rwom.tm_suckerpunch", null, null, "TM_SuckerPunch", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11147, "k_tkdwn_heavy", "rwom.tm_takedown", null, null, "TM_Takedown", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11148, "k_tkdwn_swift", "rwom.tm_takedown", null, null, "TM_Takedown", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11149, "k_tkdwn_wild", "rwom.tm_takedown", null, null, "TM_Takedown", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11150, "k_fpnch_heavy", "rwom.tm_falkenpunch", null, null, "TM_FalkenPunch", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11151, "k_fpnch_swift", "rwom.tm_falkenpunch", null, null, "TM_FalkenPunch", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11152, "k_fpnch_wild", "rwom.tm_falkenpunch", null, null, "TM_FalkenPunch", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(11153, "k_sovld_frugal", "rwom.tm_serumoverload", null, null, "TM_SerumOverload", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11154, "k_sovld_swift", "rwom.tm_serumoverload", null, null, "TM_SerumOverload", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11155, "k_sovld_wild", "rwom.tm_serumoverload", null, null, "TM_SerumOverload", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f, aetherAtCaster: true),

            new(11156, "k_dneg_frugal", "rwom.tm_diplomaticnegotiations", null, null, "TM_DiplomaticNegotiations", staminaRefund: 0.22f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11157, "k_dneg_swift", "rwom.tm_diplomaticnegotiations", null, null, "TM_DiplomaticNegotiations", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11158, "k_dneg_anima", "rwom.tm_diplomaticnegotiations", null, null, "TM_DiplomaticNegotiations", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11159, "k_gchal_frugal", "rwom.tm_grandchallenge", null, null, "TM_GrandChallenge", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11160, "k_gchal_swift", "rwom.tm_grandchallenge", null, null, "TM_GrandChallenge", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11161, "k_gchal_void", "rwom.tm_grandchallenge", null, null, "TM_GrandChallenge", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11162, "k_shst_firm", "rwom.tm_shieldstance", null, null, "TM_ShieldStance", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11163, "k_shst_swift", "rwom.tm_shieldstance", null, null, "TM_ShieldStance", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11164, "k_shst_anima", "rwom.tm_shieldstance", null, null, "TM_ShieldStance", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11165, "k_hshot_heavy", "rwom.tm_huntersshot", null, null, "TM_HuntersShot", damageFactor: 1.40f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11166, "k_hshot_swift", "rwom.tm_huntersshot", null, null, "TM_HuntersShot", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11167, "k_hshot_void", "rwom.tm_huntersshot", null, null, "TM_HuntersShot", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11168, "k_tung_frugal", "rwom.tm_trollunguent", null, null, "TM_TrollUnguent", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11169, "k_tung_swift", "rwom.tm_trollunguent", null, null, "TM_TrollUnguent", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11170, "k_tung_anima", "rwom.tm_trollunguent", null, null, "TM_TrollUnguent", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11171, "k_pvol_heavy", "rwom.tm_poisonvolley", null, null, "TM_PoisonVolley", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11172, "k_pvol_wide", "rwom.tm_poisonvolley", null, null, "TM_PoisonVolley", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11173, "k_pvol_necro", "rwom.tm_poisonvolley", null, null, "TM_PoisonVolley", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11174, "k_bedge_frugal", "rwom.tm_bladesedge", null, null, "TM_BladesEdge", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11175, "k_bedge_swift", "rwom.tm_bladesedge", null, null, "TM_BladesEdge", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11176, "k_bedge_gale", "rwom.tm_bladesedge", null, null, "TM_BladesEdge", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f, aetherAtCaster: true),

            new(11177, "k_mtrn_frugal", "rwom.tm_martialtraining", null, null, "TM_MartialTraining", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11178, "k_mtrn_swift", "rwom.tm_martialtraining", null, null, "TM_MartialTraining", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11179, "k_mtrn_ley", "rwom.tm_martialtraining", null, null, "TM_MartialTraining", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true, leyThreshold: 0.60f, leyStaminaRefund: 0.12f),

            new(11180, "k_veng_surge", "rwom.tm_vengeance", null, null, "TM_Vengeance", staminaRefund: 0.18f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11181, "k_veng_swift", "rwom.tm_vengeance", null, null, "TM_Vengeance", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11182, "k_veng_wild", "rwom.tm_vengeance", null, null, "TM_Vengeance", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f, aetherAtCaster: true),

            new(11183, "k_hbolt_heavy", "rwom.tm_hammerbolt", null, null, "TM_HammerBolt", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11184, "k_hbolt_swift", "rwom.tm_hammerbolt", null, null, "TM_HammerBolt", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11185, "k_hbolt_anima", "rwom.tm_hammerbolt", null, null, "TM_HammerBolt", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11186, "k_retrib_firm", "rwom.tm_retribution", null, null, "TM_Retribution", staminaRefund: 0.18f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11187, "k_retrib_swift", "rwom.tm_retribution", null, null, "TM_Retribution", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11188, "k_retrib_anima", "rwom.tm_retribution", null, null, "TM_Retribution", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11189, "k_ohaj_heavy", "rwom.tm_ohajiki", null, null, "TM_Ohajiki", damageFactor: 1.35f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11190, "k_ohaj_swift", "rwom.tm_ohajiki", null, null, "TM_Ohajiki", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11191, "k_ohaj_anima", "rwom.tm_ohajiki", null, null, "TM_Ohajiki", damageFactor: 1.15f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11192, "k_shizu_heavy", "rwom.tm_shizukesa", null, null, "TM_Shizukesa", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11193, "k_shizu_swift", "rwom.tm_shizukesa", null, null, "TM_Shizukesa", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11194, "k_shizu_anima", "rwom.tm_shizukesa", null, null, "TM_Shizukesa", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11195, "k_exorc_pure", "rwom.tm_exorcise", null, null, "TM_Exorcise", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11196, "k_exorc_swift", "rwom.tm_exorcise", null, null, "TM_Exorcise", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11197, "k_exorc_anima", "rwom.tm_exorcise", null, null, "TM_Exorcise", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11198, "k_ssalt_heavy", "rwom.tm_smellingsalts", null, null, "TM_SmellingSalts", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11199, "k_ssalt_wide", "rwom.tm_smellingsalts", null, null, "TM_SmellingSalts", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11200, "k_ssalt_anima", "rwom.tm_smellingsalts", null, null, "TM_SmellingSalts", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            // Mystic spiritual-charge abilities (no staminaCost)
            new(11201, "k_wdeval_firm", "rwom.tm_wardagainstevil", null, null, "TM_WardAgainstEvil", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11202, "k_wdeval_swift", "rwom.tm_wardagainstevil", null, null, "TM_WardAgainstEvil", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11203, "k_wdeval_anima", "rwom.tm_wardagainstevil", null, null, "TM_WardAgainstEvil", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11204, "k_sealp_heavy", "rwom.tm_sealofpurging", null, null, "TM_SealOfPurging", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11205, "k_sealp_wide", "rwom.tm_sealofpurging", null, null, "TM_SealOfPurging", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11206, "k_sealp_anima", "rwom.tm_sealofpurging", null, null, "TM_SealOfPurging", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11207, "k_expsl_heavy", "rwom.tm_explosiveseal", null, null, "TM_ExplosiveSeal", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11208, "k_expsl_wide", "rwom.tm_explosiveseal", null, null, "TM_ExplosiveSeal", radiusFactor: 1.25f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11209, "k_expsl_wild", "rwom.tm_explosiveseal", null, null, "TM_ExplosiveSeal", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11210, "k_absol_heavy", "rwom.tm_absolution", null, null, "TM_Absolution", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11211, "k_absol_wide", "rwom.tm_absolution", null, null, "TM_Absolution", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11212, "k_absol_anima", "rwom.tm_absolution", null, null, "TM_Absolution", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11213, "k_ofuda_heavy", "rwom.tm_ofudastor", null, null, "TM_OfudaStor", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11214, "k_ofuda_wide", "rwom.tm_ofudastor", null, null, "TM_OfudaStor", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11215, "k_ofuda_anima", "rwom.tm_ofudastor", null, null, "TM_OfudaStor", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11216, "k_darmsh_heavy", "rwom.tm_disarmingshot", null, null, "TM_DisarmingShot", damageFactor: 1.40f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11217, "k_darmsh_swift", "rwom.tm_disarmingshot", null, null, "TM_DisarmingShot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11218, "k_darmsh_void", "rwom.tm_disarmingshot", null, null, "TM_DisarmingShot", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11219, "k_vowsil_ease", "rwom.tm_vowofsilence", null, null, "TM_VowOfSilence", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11220, "k_vowsil_swift", "rwom.tm_vowofsilence", null, null, "TM_VowOfSilence", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11221, "k_vowsil_void", "rwom.tm_vowofsilence", null, null, "TM_VowOfSilence", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11222, "k_shbind_frugal", "rwom.tm_shadowbind", null, null, "TM_Shadowbind", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11223, "k_shbind_swift", "rwom.tm_shadowbind", null, null, "TM_Shadowbind", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11224, "k_shbind_void", "rwom.tm_shadowbind", null, null, "TM_Shadowbind", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11225, "k_darmbl_heavy", "rwom.tm_disarmingblow", null, null, "TM_DisarmingBlow", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11226, "k_darmbl_swift", "rwom.tm_disarmingblow", null, null, "TM_DisarmingBlow", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11227, "k_darmbl_void", "rwom.tm_disarmingblow", null, null, "TM_DisarmingBlow", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11228, "k_chpsht_heavy", "rwom.tm_cheapshot", null, null, "TM_CheapShot", damageFactor: 1.40f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11229, "k_chpsht_swift", "rwom.tm_cheapshot", null, null, "TM_CheapShot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11230, "k_chpsht_void", "rwom.tm_cheapshot", null, null, "TM_CheapShot", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11231, "k_mbane_frugal", "rwom.tm_magebanetether", null, null, "TM_MagebaneTether", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11232, "k_mbane_swift", "rwom.tm_magebanetether", null, null, "TM_MagebaneTether", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11233, "k_mbane_void", "rwom.tm_magebanetether", null, null, "TM_MagebaneTether", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11234, "k_repos_frugal", "rwom.tm_reposition", null, null, "TM_Reposition", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11235, "k_repos_swift", "rwom.tm_reposition", null, null, "TM_Reposition", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11236, "k_repos_void", "rwom.tm_reposition", null, null, "TM_Reposition", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f, aetherAtCaster: true),

            new(11237, "k_ddagg_heavy", "rwom.tm_distractingdaggers", null, null, "TM_DistractingDaggers", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11238, "k_ddagg_swift", "rwom.tm_distractingdaggers", null, null, "TM_DistractingDaggers", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11239, "k_ddagg_void", "rwom.tm_distractingdaggers", null, null, "TM_DistractingDaggers", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11240, "k_esurge_frugal", "rwom.tm_energysurge", null, null, "TM_EnergySurge", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11241, "k_esurge_swift", "rwom.tm_energysurge", null, null, "TM_EnergySurge", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11242, "k_esurge_void", "rwom.tm_energysurge", null, null, "TM_EnergySurge", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11243, "k_expen_frugal", "rwom.tm_expelenergy", null, null, "TM_ExpelEnergy", staminaRefund: 0.20f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11244, "k_expen_swift", "rwom.tm_expelenergy", null, null, "TM_ExpelEnergy", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11245, "k_expen_ley", "rwom.tm_expelenergy", null, null, "TM_ExpelEnergy", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(11246, "k_aolgt_surge", "rwom.tm_auraoflight", null, null, "TM_AuraOfLight", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11247, "k_aolgt_swift", "rwom.tm_auraoflight", null, null, "TM_AuraOfLight", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11248, "k_aolgt_anima", "rwom.tm_auraoflight", null, null, "TM_AuraOfLight", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11249, "k_wdark_surge", "rwom.tm_wreathofdarkness", null, null, "TM_WreathOfDarkness", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11250, "k_wdark_swift", "rwom.tm_wreathofdarkness", null, null, "TM_WreathOfDarkness", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11251, "k_wdark_void", "rwom.tm_wreathofdarkness", null, null, "TM_WreathOfDarkness", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11252, "k_twil_surge", "rwom.tm_twilight", null, null, "TM_Twilight", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11253, "k_twil_swift", "rwom.tm_twilight", null, null, "TM_Twilight", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11254, "k_twil_ley", "rwom.tm_twilight", null, null, "TM_Twilight", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11255, "k_dskst_frugal", "rwom.tm_duskstep", null, null, "TM_Duskstep", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11256, "k_dskst_swift", "rwom.tm_duskstep", null, null, "TM_Duskstep", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11257, "k_dskst_void", "rwom.tm_duskstep", null, null, "TM_Duskstep", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11258, "k_eclip_wide", "rwom.tm_eclipse", null, null, "TM_Eclipse", radiusFactor: 1.20f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11259, "k_eclip_swift", "rwom.tm_eclipse", null, null, "TM_Eclipse", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11260, "k_eclip_void", "rwom.tm_eclipse", null, null, "TM_Eclipse", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f, aetherAtCaster: true),

            new(11261, "k_umbra_heavy", "rwom.tm_umbra", null, null, "TM_Umbra", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11262, "k_umbra_swift", "rwom.tm_umbra", null, null, "TM_Umbra", staminaCostFactor: 0.78f, cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11263, "k_umbra_void", "rwom.tm_umbra", null, null, "TM_Umbra", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11264, "k_nfall_heavy", "rwom.tm_nightfall", null, null, "TM_Nightfall", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11265, "k_nfall_swift", "rwom.tm_nightfall", null, null, "TM_Nightfall", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11266, "k_nfall_void", "rwom.tm_nightfall", null, null, "TM_Nightfall", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11267, "k_labond_frugal", "rwom.tm_lesseranimalbond", null, null, "TM_LesserAnimalBond", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11268, "k_labond_swift", "rwom.tm_lesseranimalbond", null, null, "TM_LesserAnimalBond", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11269, "k_labond_anima", "rwom.tm_lesseranimalbond", null, null, "TM_LesserAnimalBond", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11270, "k_astorm_heavy", "rwom.tm_approachingstorm", null, null, "TM_ApproachingStorm", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11271, "k_astorm_wide", "rwom.tm_approachingstorm", null, null, "TM_ApproachingStorm", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11272, "k_astorm_wild", "rwom.tm_approachingstorm", null, null, "TM_ApproachingStorm", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11273, "k_disch_volt", "rwom.tm_discharge", null, null, "TM_Discharge", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11274, "k_disch_swift", "rwom.tm_discharge", null, null, "TM_Discharge", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11275, "k_disch_wild", "rwom.tm_discharge", null, null, "TM_Discharge", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11276, "k_levfl_frugal", "rwom.tm_levinflight", null, null, "TM_Levinflight", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11277, "k_levfl_swift", "rwom.tm_levinflight", null, null, "TM_Levinflight", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11278, "k_levfl_wild", "rwom.tm_levinflight", null, null, "TM_Levinflight", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11279, "k_tcall_volt", "rwom.tm_thundercall", null, null, "TM_ThunderCall", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11280, "k_tcall_swift", "rwom.tm_thundercall", null, null, "TM_ThunderCall", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11281, "k_tcall_wild", "rwom.tm_thundercall", null, null, "TM_ThunderCall", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11282, "k_fulmi_volt", "rwom.tm_fulmination", null, null, "TM_Fulmination", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11283, "k_fulmi_swift", "rwom.tm_fulmination", null, null, "TM_Fulmination", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11284, "k_fulmi_wild", "rwom.tm_fulmination", null, null, "TM_Fulmination", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11285, "k_taegs_firm", "rwom.tm_thunderaegis", null, null, "TM_ThunderAegis", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11286, "k_taegs_swift", "rwom.tm_thunderaegis", null, null, "TM_ThunderAegis", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11287, "k_taegs_wild", "rwom.tm_thunderaegis", null, null, "TM_ThunderAegis", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11288, "k_chrsh_heavy", "rwom.tm_chronoshot", null, null, "TM_ChronoShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11289, "k_chrsh_swift", "rwom.tm_chronoshot", null, null, "TM_ChronoShot", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11290, "k_chrsh_void", "rwom.tm_chronoshot", null, null, "TM_ChronoShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11291, "k_kneel_frugal", "rwom.tm_kneel", null, null, "TM_Kneel", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11292, "k_kneel_swift", "rwom.tm_kneel", null, null, "TM_Kneel", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11293, "k_kneel_ley", "rwom.tm_kneel", null, null, "TM_Kneel", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f, aetherAtCaster: true),

            new(11294, "k_fact_ease", "rwom.tm_freeaction", null, null, "TM_FreeAction", staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11295, "k_fact_swift", "rwom.tm_freeaction", null, null, "TM_FreeAction", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11296, "k_fact_gale", "rwom.tm_freeaction", null, null, "TM_FreeAction", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.40f, aetherBurstStrength: 0.58f, aetherAtCaster: true),

            new(11297, "k_drnsh_frugal", "rwom.tm_drainshot", null, null, "TM_DrainShot", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11298, "k_drnsh_swift", "rwom.tm_drainshot", null, null, "TM_DrainShot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11299, "k_drnsh_void", "rwom.tm_drainshot", null, null, "TM_DrainShot", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11300, "k_hfire_heavy", "rwom.tm_hipfire", null, null, "TM_Hipfire", damageFactor: 1.40f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11301, "k_hfire_swift", "rwom.tm_hipfire", null, null, "TM_Hipfire", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11302, "k_hfire_wild", "rwom.tm_hipfire", null, null, "TM_Hipfire", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11303, "k_unld_heavy", "rwom.tm_unload", null, null, "TM_Unload", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11304, "k_unld_swift", "rwom.tm_unload", null, null, "TM_Unload", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11305, "k_unld_wild", "rwom.tm_unload", null, null, "TM_Unload", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11306, "k_djudgd_heavy", "rwom.tm_deathsjudgmentd", null, null, "TM_DeathsJudgmentD", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11307, "k_djudgd_swift", "rwom.tm_deathsjudgmentd", null, null, "TM_DeathsJudgmentD", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11308, "k_djudgd_void", "rwom.tm_deathsjudgmentd", null, null, "TM_DeathsJudgmentD", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11309, "k_oitc_frugal", "rwom.tm_oneinthechamber", null, null, "TM_OneInTheChamber", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11310, "k_oitc_swift", "rwom.tm_oneinthechamber", null, null, "TM_OneInTheChamber", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11311, "k_oitc_ley", "rwom.tm_oneinthechamber", null, null, "TM_OneInTheChamber", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11312, "k_ghookd_frugal", "rwom.tm_grapplinghookd", null, null, "TM_GrapplingHookD", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11313, "k_ghookd_swift", "rwom.tm_grapplinghookd", null, null, "TM_GrapplingHookD", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11314, "k_ghookd_gale", "rwom.tm_grapplinghookd", null, null, "TM_GrapplingHookD", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            // === Kure Might F3 (230..344 = 115 powers = 345 choices: 11315..11659) ===
            new(11315, "k_ssteal_frugal", "rwom.tm_spellsteal", null, null, "TM_Spellsteal", staminaRefund: 0.04f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11316, "k_ssteal_swift", "rwom.tm_spellsteal", null, null, "TM_Spellsteal", staminaCostFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11317, "k_ssteal_void", "rwom.tm_spellsteal", null, null, "TM_Spellsteal", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11318, "k_absorb_frugal", "rwom.tm_absorb", null, null, "TM_Absorb", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11319, "k_absorb_swift", "rwom.tm_absorb", null, null, "TM_Absorb", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11320, "k_absorb_void", "rwom.tm_absorb", null, null, "TM_Absorb", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11321, "k_tease_frugal", "rwom.tm_tease", null, null, "TM_Tease", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11322, "k_tease_swift", "rwom.tm_tease", null, null, "TM_Tease", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11323, "k_tease_void", "rwom.tm_tease", null, null, "TM_Tease", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11324, "k_scloak_frugal", "rwom.tm_shadowcloak", null, null, "TM_ShadowCloak", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11325, "k_scloak_swift", "rwom.tm_shadowcloak", null, null, "TM_ShadowCloak", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11326, "k_scloak_void", "rwom.tm_shadowcloak", null, null, "TM_ShadowCloak", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11327, "k_jump_heavy", "rwom.tm_jump", null, null, "TM_Jump", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11328, "k_jump_swift", "rwom.tm_jump", null, null, "TM_Jump", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11329, "k_jump_gale", "rwom.tm_jump", null, null, "TM_Jump", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11330, "k_spine_heavy", "rwom.tm_spineshatterdive", null, null, "TM_SpineshatterDive", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11331, "k_spine_swift", "rwom.tm_spineshatterdive", null, null, "TM_SpineshatterDive", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11332, "k_spine_wild", "rwom.tm_spineshatterdive", null, null, "TM_SpineshatterDive", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11333, "k_dfdive_scorch", "rwom.tm_dragonfiredive", null, null, "TM_DragonfireDive", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11334, "k_dfdive_wide", "rwom.tm_dragonfiredive", null, null, "TM_DragonfireDive", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11335, "k_dfdive_wild", "rwom.tm_dragonfiredive", null, null, "TM_DragonfireDive", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11336, "k_spdive_frugal", "rwom.tm_spiraldive", null, null, "TM_SpiralDive", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11337, "k_spdive_swift", "rwom.tm_spiraldive", null, null, "TM_SpiralDive", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11338, "k_spdive_wild", "rwom.tm_spiraldive", null, null, "TM_SpiralDive", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11339, "k_mirdve_heavy", "rwom.tm_miragedive", null, null, "TM_MirageDive", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11340, "k_mirdve_wide", "rwom.tm_miragedive", null, null, "TM_MirageDive", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11341, "k_mirdve_gale", "rwom.tm_miragedive", null, null, "TM_MirageDive", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11342, "k_sthrst_heavy", "rwom.tm_sonicthrust", null, null, "TM_SonicThrust", damageFactor: 1.35f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11343, "k_sthrst_swift", "rwom.tm_sonicthrust", null, null, "TM_SonicThrust", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11344, "k_sthrst_gale", "rwom.tm_sonicthrust", null, null, "TM_SonicThrust", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11345, "k_disemb_heavy", "rwom.tm_disembowel", null, null, "TM_Disembowel", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11346, "k_disemb_swift", "rwom.tm_disembowel", null, null, "TM_Disembowel", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11347, "k_disemb_necro", "rwom.tm_disembowel", null, null, "TM_Disembowel", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11348, "k_geirs_frugal", "rwom.tm_geirskogul", null, null, "TM_Geirskogul", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11349, "k_geirs_swift", "rwom.tm_geirskogul", null, null, "TM_Geirskogul", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11350, "k_geirs_wild", "rwom.tm_geirskogul", null, null, "TM_Geirskogul", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11351, "k_ejump_frugal", "rwom.tm_elusivejump", null, null, "TM_ElusiveJump", staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11352, "k_ejump_swift", "rwom.tm_elusivejump", null, null, "TM_ElusiveJump", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11353, "k_ejump_gale", "rwom.tm_elusivejump", null, null, "TM_ElusiveJump", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11354, "k_botd_frugal", "rwom.tm_bloodofthedragon", null, null, "TM_BloodOfTheDragon", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11355, "k_botd_swift", "rwom.tm_bloodofthedragon", null, null, "TM_BloodOfTheDragon", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11356, "k_botd_wild", "rwom.tm_bloodofthedragon", null, null, "TM_BloodOfTheDragon", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f, aetherAtCaster: true),

            new(11357, "k_sdive_heavy", "rwom.tm_stardiver", null, null, "TM_Stardiver", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11358, "k_sdive_wide", "rwom.tm_stardiver", null, null, "TM_Stardiver", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11359, "k_sdive_wild", "rwom.tm_stardiver", null, null, "TM_Stardiver", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 1.00f, aetherBurstStrength: 0.85f),

            new(11360, "k_pickp_frugal", "rwom.tm_pickpocket", null, null, "TM_Pickpocket", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11361, "k_pickp_swift", "rwom.tm_pickpocket", null, null, "TM_Pickpocket", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11362, "k_pickp_void", "rwom.tm_pickpocket", null, null, "TM_Pickpocket", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11363, "k_reld_frugal", "rwom.tm_reload", null, null, "TM_Reload", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11364, "k_reld_swift", "rwom.tm_reload", null, null, "TM_Reload", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11365, "k_reld_wild", "rwom.tm_reload", null, null, "TM_Reload", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11366, "k_acall_surge", "rwom.tm_aethercall", null, null, "TM_Aethercall", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11367, "k_acall_swift", "rwom.tm_aethercall", null, null, "TM_Aethercall", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11368, "k_acall_ley", "rwom.tm_aethercall", null, null, "TM_Aethercall", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11369, "k_dzone_heavy", "rwom.tm_dangerzone", null, null, "TM_DangerZone", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11370, "k_dzone_swift", "rwom.tm_dangerzone", null, null, "TM_DangerZone", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11371, "k_dzone_wild", "rwom.tm_dangerzone", null, null, "TM_DangerZone", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11372, "k_brsh_heavy", "rwom.tm_brutalshell", null, null, "TM_BrutalShell", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11373, "k_brsh_swift", "rwom.tm_brutalshell", null, null, "TM_BrutalShell", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11374, "k_brsh_wild", "rwom.tm_brutalshell", null, null, "TM_BrutalShell", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11375, "k_rdiv_frugal", "rwom.tm_roughdivide", null, null, "TM_RoughDivide", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11376, "k_rdiv_swift", "rwom.tm_roughdivide", null, null, "TM_RoughDivide", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11377, "k_rdiv_wild", "rwom.tm_roughdivide", null, null, "TM_RoughDivide", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            // Gunbreaker cartridge abilities (no staminaCost)
            new(11378, "k_sbrk_heavy", "rwom.tm_sonicbreak", null, null, "TM_SonicBreak", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11379, "k_sbrk_wide", "rwom.tm_sonicbreak", null, null, "TM_SonicBreak", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11380, "k_sbrk_wild", "rwom.tm_sonicbreak", null, null, "TM_SonicBreak", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11381, "k_bshk_heavy", "rwom.tm_bowshock", null, null, "TM_BowShock", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11382, "k_bshk_wide", "rwom.tm_bowshock", null, null, "TM_BowShock", radiusFactor: 1.25f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11383, "k_bshk_wild", "rwom.tm_bowshock", null, null, "TM_BowShock", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11384, "k_jrip_heavy", "rwom.tm_jugularrip", null, null, "TM_JugularRip", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11385, "k_jrip_swift", "rwom.tm_jugularrip", null, null, "TM_JugularRip", cooldownFactor: 0.70f, staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11386, "k_jrip_wild", "rwom.tm_jugularrip", null, null, "TM_JugularRip", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11387, "k_nebula_firm", "rwom.tm_nebula", null, null, "TM_Nebula", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11388, "k_nebula_swift", "rwom.tm_nebula", null, null, "TM_Nebula", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11389, "k_nebula_anima", "rwom.tm_nebula", null, null, "TM_Nebula", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11390, "k_hvel_surge", "rwom.tm_hypervelocity", null, null, "TM_Hypervelocity", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11391, "k_hvel_swift", "rwom.tm_hypervelocity", null, null, "TM_Hypervelocity", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11392, "k_hvel_wild", "rwom.tm_hypervelocity", null, null, "TM_Hypervelocity", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11393, "k_contin_heavy", "rwom.tm_continuation", null, null, "TM_Continuation", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11394, "k_contin_wide", "rwom.tm_continuation", null, null, "TM_Continuation", radiusFactor: 1.25f, staminaCostFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11395, "k_contin_wild", "rwom.tm_continuation", null, null, "TM_Continuation", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11396, "k_sbol_surge", "rwom.tm_superbolide", null, null, "TM_Superbolide", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11397, "k_sbol_swift", "rwom.tm_superbolide", null, null, "TM_Superbolide", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11398, "k_sbol_anima", "rwom.tm_superbolide", null, null, "TM_Superbolide", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f, aetherAtCaster: true),

            new(11399, "k_ddown_heavy", "rwom.tm_doubledown", null, null, "TM_DoubleDown", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11400, "k_ddown_wide", "rwom.tm_doubledown", null, null, "TM_DoubleDown", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11401, "k_ddown_wild", "rwom.tm_doubledown", null, null, "TM_DoubleDown", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(11402, "k_hksht_heavy", "rwom.tm_hookshot", null, null, "TM_HookShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11403, "k_hksht_swift", "rwom.tm_hookshot", null, null, "TM_HookShot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11404, "k_hksht_gale", "rwom.tm_hookshot", null, null, "TM_HookShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11405, "k_sndst_heavy", "rwom.tm_sandstrike", null, null, "TM_SandStrike", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11406, "k_sndst_swift", "rwom.tm_sandstrike", null, null, "TM_SandStrike", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11407, "k_sndst_wild", "rwom.tm_sandstrike", null, null, "TM_SandStrike", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11408, "k_ngrit_firm", "rwom.tm_nomadsgrit", null, null, "TM_NomadsGrit", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11409, "k_ngrit_swift", "rwom.tm_nomadsgrit", null, null, "TM_NomadsGrit", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11410, "k_ngrit_anima", "rwom.tm_nomadsgrit", null, null, "TM_NomadsGrit", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11411, "k_offst_heavy", "rwom.tm_offhandstab", null, null, "TM_OffhandStab", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11412, "k_offst_swift", "rwom.tm_offhandstab", null, null, "TM_OffhandStab", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11413, "k_offst_void", "rwom.tm_offhandstab", null, null, "TM_OffhandStab", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11414, "k_hstabs_heavy", "rwom.tm_heartstab", null, null, "TM_HeartStab", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11415, "k_hstabs_swift", "rwom.tm_heartstab", null, null, "TM_HeartStab", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11416, "k_hstabs_void", "rwom.tm_heartstab", null, null, "TM_HeartStab", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11417, "k_pbshn_heavy", "rwom.tm_pointblankshot", null, null, "TM_PointBlankShot", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11418, "k_pbshn_swift", "rwom.tm_pointblankshot", null, null, "TM_PointBlankShot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11419, "k_pbshn_gale", "rwom.tm_pointblankshot", null, null, "TM_PointBlankShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11420, "k_hobl_heavy", "rwom.tm_hailofblades", null, null, "TM_HailOfBlades", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11421, "k_hobl_swift", "rwom.tm_hailofblades", null, null, "TM_HailOfBlades", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11422, "k_hobl_gale", "rwom.tm_hailofblades", null, null, "TM_HailOfBlades", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11423, "k_brarr_heavy", "rwom.tm_broadheadarrow", null, null, "TM_BroadheadArrow", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11424, "k_brarr_swift", "rwom.tm_broadheadarrow", null, null, "TM_BroadheadArrow", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11425, "k_brarr_gale", "rwom.tm_broadheadarrow", null, null, "TM_BroadheadArrow", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11426, "k_shsht_heavy", "rwom.tm_shadowshot", null, null, "TM_ShadowShot", damageFactor: 1.35f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11427, "k_shsht_swift", "rwom.tm_shadowshot", null, null, "TM_ShadowShot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11428, "k_shsht_void", "rwom.tm_shadowshot", null, null, "TM_ShadowShot", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11429, "k_suns_scorch", "rwom.tm_sunshot", null, null, "TM_SunShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11430, "k_suns_wide", "rwom.tm_sunshot", null, null, "TM_SunShot", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11431, "k_suns_wild", "rwom.tm_sunshot", null, null, "TM_SunShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11432, "k_combs_scorch", "rwom.tm_combustionshot", null, null, "TM_CombustionShot", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11433, "k_combs_wide", "rwom.tm_combustionshot", null, null, "TM_CombustionShot", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11434, "k_combs_wild", "rwom.tm_combustionshot", null, null, "TM_CombustionShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11435, "k_gusta_surge", "rwom.tm_gustarrow", null, null, "TM_GustArrow", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11436, "k_gusta_swift", "rwom.tm_gustarrow", null, null, "TM_GustArrow", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11437, "k_gusta_gale", "rwom.tm_gustarrow", null, null, "TM_GustArrow", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11438, "k_skirm_heavy", "rwom.tm_skirmishersshot", null, null, "TM_SkirmishersShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11439, "k_skirm_swift", "rwom.tm_skirmishersshot", null, null, "TM_SkirmishersShot", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11440, "k_skirm_gale", "rwom.tm_skirmishersshot", null, null, "TM_SkirmishersShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11441, "k_rflame_surge", "rwom.tm_riddleofflame", null, null, "TM_RiddleOfFlame", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11442, "k_rflame_swift", "rwom.tm_riddleofflame", null, null, "TM_RiddleOfFlame", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11443, "k_rflame_wild", "rwom.tm_riddleofflame", null, null, "TM_RiddleOfFlame", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f, aetherAtCaster: true),

            new(11444, "k_larrw_flare", "rwom.tm_lightarrow", null, null, "TM_LightArrow", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11445, "k_larrw_wide", "rwom.tm_lightarrow", null, null, "TM_LightArrow", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11446, "k_larrw_anima", "rwom.tm_lightarrow", null, null, "TM_LightArrow", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(11447, "k_hotsh_volt", "rwom.tm_hotshot", null, null, "TM_HotShot", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11448, "k_hotsh_swift", "rwom.tm_hotshot", null, null, "TM_HotShot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11449, "k_hotsh_wild", "rwom.tm_hotshot", null, null, "TM_HotShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11450, "k_hblst_heavy", "rwom.tm_heatblast", null, null, "TM_HeatBlast", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11451, "k_hblst_swift", "rwom.tm_heatblast", null, null, "TM_HeatBlast", staminaCostFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11452, "k_hblst_wild", "rwom.tm_heatblast", null, null, "TM_HeatBlast", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11453, "k_gauss_heavy", "rwom.tm_gaussround", null, null, "TM_GaussRound", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11454, "k_gauss_swift", "rwom.tm_gaussround", null, null, "TM_GaussRound", staminaCostFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11455, "k_gauss_void", "rwom.tm_gaussround", null, null, "TM_GaussRound", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11456, "k_drill_heavy", "rwom.tm_drill", null, null, "TM_Drill", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11457, "k_drill_swift", "rwom.tm_drill", null, null, "TM_Drill", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11458, "k_drill_wild", "rwom.tm_drill", null, null, "TM_Drill", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11459, "k_dril2_heavy", "rwom.tm_drillmk2", null, null, "TM_DrillMk2", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11460, "k_dril2_wide", "rwom.tm_drillmk2", null, null, "TM_DrillMk2", radiusFactor: 1.28f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11461, "k_dril2_wild", "rwom.tm_drillmk2", null, null, "TM_DrillMk2", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11462, "k_splsh_heavy", "rwom.tm_splitshot", null, null, "TM_SplitShot", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11463, "k_splsh_swift", "rwom.tm_splitshot", null, null, "TM_SplitShot", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11464, "k_splsh_wild", "rwom.tm_splitshot", null, null, "TM_SplitShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11465, "k_reass_surge", "rwom.tm_reassemble", null, null, "TM_Reassemble", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11466, "k_reass_swift", "rwom.tm_reassemble", null, null, "TM_Reassemble", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11467, "k_reass_wild", "rwom.tm_reassemble", null, null, "TM_Reassemble", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11468, "k_creld_surge", "rwom.tm_cleanreload", null, null, "TM_CleanReload", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11469, "k_creld_swift", "rwom.tm_cleanreload", null, null, "TM_CleanReload", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11470, "k_creld_wild", "rwom.tm_cleanreload", null, null, "TM_CleanReload", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f, aetherAtCaster: true),

            new(11471, "k_hgrz_heavy", "rwom.tm_headgraze", null, null, "TM_HeadGraze", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11472, "k_hgrz_swift", "rwom.tm_headgraze", null, null, "TM_HeadGraze", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11473, "k_hgrz_void", "rwom.tm_headgraze", null, null, "TM_HeadGraze", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11474, "k_deton_heavy", "rwom.tm_detonator", null, null, "TM_Detonator", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11475, "k_deton_wide", "rwom.tm_detonator", null, null, "TM_Detonator", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11476, "k_deton_wild", "rwom.tm_detonator", null, null, "TM_Detonator", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(11477, "k_nansht_surge", "rwom.tm_naniteshot", null, null, "TM_NaniteShot", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11478, "k_nansht_swift", "rwom.tm_naniteshot", null, null, "TM_NaniteShot", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11479, "k_nansht_anima", "rwom.tm_naniteshot", null, null, "TM_NaniteShot", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11480, "k_flspl_scorch", "rwom.tm_flamesplitter", null, null, "TM_FlameSplitter", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11481, "k_flspl_swift", "rwom.tm_flamesplitter", null, null, "TM_FlameSplitter", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11482, "k_flspl_wild", "rwom.tm_flamesplitter", null, null, "TM_FlameSplitter", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11483, "k_bstab_surge", "rwom.tm_barrelstabilizer", null, null, "TM_BarrelStabilizer", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11484, "k_bstab_swift", "rwom.tm_barrelstabilizer", null, null, "TM_BarrelStabilizer", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11485, "k_bstab_wild", "rwom.tm_barrelstabilizer", null, null, "TM_BarrelStabilizer", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11486, "k_orit_frugal", "rwom.tm_openingritual", null, null, "TM_OpeningRitual", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11487, "k_orit_swift", "rwom.tm_openingritual", null, null, "TM_OpeningRitual", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11488, "k_orit_necro", "rwom.tm_openingritual", null, null, "TM_OpeningRitual", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11489, "k_dgrsp_heavy", "rwom.tm_darkgrasp", null, null, "TM_DarkGrasp", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11490, "k_dgrsp_swift", "rwom.tm_darkgrasp", null, null, "TM_DarkGrasp", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11491, "k_dgrsp_necro", "rwom.tm_darkgrasp", null, null, "TM_DarkGrasp", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11492, "k_adran_heavy", "rwom.tm_abyssaldrain", null, null, "TM_AbyssalDrain", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11493, "k_adran_wide", "rwom.tm_abyssaldrain", null, null, "TM_AbyssalDrain", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11494, "k_adran_necro", "rwom.tm_abyssaldrain", null, null, "TM_AbyssalDrain", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11495, "k_tbn_firm", "rwom.tm_theblackestnight", null, null, "TM_TheBlackestNight", staminaRefund: 0.16f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11496, "k_tbn_swift", "rwom.tm_theblackestnight", null, null, "TM_TheBlackestNight", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11497, "k_tbn_necro", "rwom.tm_theblackestnight", null, null, "TM_TheBlackestNight", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11498, "k_wwind_frugal", "rwom.tm_whistlingwind", null, null, "TM_WhistlingWind", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11499, "k_wwind_swift", "rwom.tm_whistlingwind", null, null, "TM_WhistlingWind", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11500, "k_wwind_gale", "rwom.tm_whistlingwind", null, null, "TM_WhistlingWind", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11501, "k_tomah_heavy", "rwom.tm_tomahawk", null, null, "TM_Tomahawk", damageFactor: 1.32f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11502, "k_tomah_swift", "rwom.tm_tomahawk", null, null, "TM_Tomahawk", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11503, "k_tomah_wild", "rwom.tm_tomahawk", null, null, "TM_Tomahawk", damageFactor: 1.15f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11504, "k_steye_heavy", "rwom.tm_stormseye", null, null, "TM_StormsEye", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11505, "k_steye_swift", "rwom.tm_stormseye", null, null, "TM_StormsEye", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11506, "k_steye_wild", "rwom.tm_stormseye", null, null, "TM_StormsEye", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11507, "k_holmg_firm", "rwom.tm_holmgang", null, null, "TM_Holmgang", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11508, "k_holmg_swift", "rwom.tm_holmgang", null, null, "TM_Holmgang", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11509, "k_holmg_anima", "rwom.tm_holmgang", null, null, "TM_Holmgang", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11510, "k_cfury_frugal", "rwom.tm_coldfury", null, null, "TM_ColdFury", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11511, "k_cfury_swift", "rwom.tm_coldfury", null, null, "TM_ColdFury", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11512, "k_cfury_void", "rwom.tm_coldfury", null, null, "TM_ColdFury", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11513, "k_equil_frugal", "rwom.tm_equilibrium", null, null, "TM_Equilibrium", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11514, "k_equil_swift", "rwom.tm_equilibrium", null, null, "TM_Equilibrium", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11515, "k_equil_anima", "rwom.tm_equilibrium", null, null, "TM_Equilibrium", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            // Warrior Chi abilities (no staminaCost)
            new(11516, "k_rawin_firm", "rwom.tm_rawintuition", null, null, "TM_RawIntuition", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11517, "k_rawin_swift", "rwom.tm_rawintuition", null, null, "TM_RawIntuition", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11518, "k_rawin_anima", "rwom.tm_rawintuition", null, null, "TM_RawIntuition", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11519, "k_repri_firm", "rwom.tm_reprisal", null, null, "TM_Reprisal", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11520, "k_repri_swift", "rwom.tm_reprisal", null, null, "TM_Reprisal", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11521, "k_repri_anima", "rwom.tm_reprisal", null, null, "TM_Reprisal", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11522, "k_fclv_heavy", "rwom.tm_fellcleave", null, null, "TM_FellCleave", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11523, "k_fclv_swift", "rwom.tm_fellcleave", null, null, "TM_FellCleave", staminaRefund: 0.05f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11524, "k_fclv_wild", "rwom.tm_fellcleave", null, null, "TM_FellCleave", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11525, "k_upheav_heavy", "rwom.tm_upheaval", null, null, "TM_Upheaval", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11526, "k_upheav_wide", "rwom.tm_upheaval", null, null, "TM_Upheaval", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11527, "k_upheav_wild", "rwom.tm_upheaval", null, null, "TM_Upheaval", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11528, "k_shelt_firm", "rwom.tm_sheltron", null, null, "TM_Sheltron", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11529, "k_shelt_swift", "rwom.tm_sheltron", null, null, "TM_Sheltron", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11530, "k_shelt_anima", "rwom.tm_sheltron", null, null, "TM_Sheltron", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11531, "k_onslt_heavy", "rwom.tm_onslaught", null, null, "TM_Onslaught", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11532, "k_onslt_wide", "rwom.tm_onslaught", null, null, "TM_Onslaught", radiusFactor: 1.25f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11533, "k_onslt_wild", "rwom.tm_onslaught", null, null, "TM_Onslaught", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11534, "k_infurw_surge", "rwom.tm_infuriatew", null, null, "TM_InfuriateW", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11535, "k_infurw_swift", "rwom.tm_infuriatew", null, null, "TM_InfuriateW", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11536, "k_infurw_wild", "rwom.tm_infuriatew", null, null, "TM_InfuriateW", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(11537, "k_ichaos_heavy", "rwom.tm_innerchaos", null, null, "TM_InnerChaos", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11538, "k_ichaos_wide", "rwom.tm_innerchaos", null, null, "TM_InnerChaos", radiusFactor: 1.25f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11539, "k_ichaos_wild", "rwom.tm_innerchaos", null, null, "TM_InnerChaos", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(11540, "k_sioff_surge", "rwom.tm_shakeitoff", null, null, "TM_ShakeItOff", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11541, "k_sioff_swift", "rwom.tm_shakeitoff", null, null, "TM_ShakeItOff", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11542, "k_sioff_anima", "rwom.tm_shakeitoff", null, null, "TM_ShakeItOff", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(11543, "k_interv_frugal", "rwom.tm_intervene", null, null, "TM_Intervene", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11544, "k_interv_swift", "rwom.tm_intervene", null, null, "TM_Intervene", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11545, "k_interv_anima", "rwom.tm_intervene", null, null, "TM_Intervene", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11546, "k_clem_pure", "rwom.tm_clemency", null, null, "TM_Clemency", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11547, "k_clem_swift", "rwom.tm_clemency", null, null, "TM_Clemency", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11548, "k_clem_anima", "rwom.tm_clemency", null, null, "TM_Clemency", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11549, "k_sentg_firm", "rwom.tm_sentinelg", null, null, "TM_SentinelG", staminaRefund: 0.16f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11550, "k_sentg_swift", "rwom.tm_sentinelg", null, null, "TM_SentinelG", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11551, "k_sentg_anima", "rwom.tm_sentinelg", null, null, "TM_SentinelG", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(11552, "k_atone_heavy", "rwom.tm_atonement", null, null, "TM_Atonement", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11553, "k_atone_swift", "rwom.tm_atonement", null, null, "TM_Atonement", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11554, "k_atone_anima", "rwom.tm_atonement", null, null, "TM_Atonement", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11555, "k_dveil_firm", "rwom.tm_divineveil", null, null, "TM_DivineVeil", staminaRefund: 0.04f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11556, "k_dveil_swift", "rwom.tm_divineveil", null, null, "TM_DivineVeil", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11557, "k_dveil_anima", "rwom.tm_divineveil", null, null, "TM_DivineVeil", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11558, "k_twill_surge", "rwom.tm_temperedwill", null, null, "TM_TemperedWill", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11559, "k_twill_swift", "rwom.tm_temperedwill", null, null, "TM_TemperedWill", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11560, "k_twill_anima", "rwom.tm_temperedwill", null, null, "TM_TemperedWill", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11561, "k_requi_frugal", "rwom.tm_requiescat", null, null, "TM_Requiescat", staminaRefund: 0.16f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11562, "k_requi_swift", "rwom.tm_requiescat", null, null, "TM_Requiescat", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11563, "k_requi_ley", "rwom.tm_requiescat", null, null, "TM_Requiescat", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(11564, "k_confi_heavy", "rwom.tm_confiteor", null, null, "TM_Confiteor", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11565, "k_confi_wide", "rwom.tm_confiteor", null, null, "TM_Confiteor", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11566, "k_confi_anima", "rwom.tm_confiteor", null, null, "TM_Confiteor", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11567, "k_epfrg_surge", "rwom.tm_engagephotonforge", null, null, "TM_EngagePhotonForge", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11568, "k_epfrg_swift", "rwom.tm_engagephotonforge", null, null, "TM_EngagePhotonForge", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11569, "k_epfrg_wild", "rwom.tm_engagephotonforge", null, null, "TM_EngagePhotonForge", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(11570, "k_flcut_heavy", "rwom.tm_flashcutter", null, null, "TM_FlashCutter", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11571, "k_flcut_swift", "rwom.tm_flashcutter", null, null, "TM_FlashCutter", staminaCostFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11572, "k_flcut_wild", "rwom.tm_flashcutter", null, null, "TM_FlashCutter", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11573, "k_hlp_heavy", "rwom.tm_hololeap", null, null, "TM_HoloLeap", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11574, "k_hlp_swift", "rwom.tm_hololeap", null, null, "TM_HoloLeap", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11575, "k_hlp_wild", "rwom.tm_hololeap", null, null, "TM_HoloLeap", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11576, "k_cburst_heavy", "rwom.tm_coronaburst", null, null, "TM_CoronaBurst", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11577, "k_cburst_wide", "rwom.tm_coronaburst", null, null, "TM_CoronaBurst", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11578, "k_cburst_wild", "rwom.tm_coronaburst", null, null, "TM_CoronaBurst", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11579, "k_pblitz_heavy", "rwom.tm_photonblitz", null, null, "TM_PhotonBlitz", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11580, "k_pblitz_swift", "rwom.tm_photonblitz", null, null, "TM_PhotonBlitz", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11581, "k_pblitz_wild", "rwom.tm_photonblitz", null, null, "TM_PhotonBlitz", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11582, "k_hshock_heavy", "rwom.tm_holographicshockwave", null, null, "TM_HolographicShockwave", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11583, "k_hshock_wide", "rwom.tm_holographicshockwave", null, null, "TM_HolographicShockwave", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11584, "k_hshock_wild", "rwom.tm_holographicshockwave", null, null, "TM_HolographicShockwave", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11585, "k_ldisk_heavy", "rwom.tm_laserdisk", null, null, "TM_LaserDisk", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11586, "k_ldisk_swift", "rwom.tm_laserdisk", null, null, "TM_LaserDisk", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11587, "k_ldisk_wild", "rwom.tm_laserdisk", null, null, "TM_LaserDisk", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11588, "k_coolb_frugal", "rwom.tm_coolantblast", null, null, "TM_CoolantBlast", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11589, "k_coolb_swift", "rwom.tm_coolantblast", null, null, "TM_CoolantBlast", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11590, "k_coolb_anima", "rwom.tm_coolantblast", null, null, "TM_CoolantBlast", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11591, "k_copen_surge", "rwom.tm_coldopen", null, null, "TM_ColdOpen", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11592, "k_copen_swift", "rwom.tm_coldopen", null, null, "TM_ColdOpen", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11593, "k_copen_wild", "rwom.tm_coldopen", null, null, "TM_ColdOpen", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11594, "k_pwall_firm", "rwom.tm_photonwall", null, null, "TM_PhotonWall", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11595, "k_pwall_swift", "rwom.tm_photonwall", null, null, "TM_PhotonWall", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11596, "k_pwall_anima", "rwom.tm_photonwall", null, null, "TM_PhotonWall", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11597, "k_plcan_heavy", "rwom.tm_primelightcannon", null, null, "TM_PrimeLightCannon", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11598, "k_plcan_wide", "rwom.tm_primelightcannon", null, null, "TM_PrimeLightCannon", radiusFactor: 1.22f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11599, "k_plcan_wild", "rwom.tm_primelightcannon", null, null, "TM_PrimeLightCannon", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.90f, aetherBurstStrength: 0.80f),

            new(11600, "k_apae_frugal", "rwom.tm_armyspaeon", null, null, "TM_ArmysPaeon", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11601, "k_apae_swift", "rwom.tm_armyspaeon", null, null, "TM_ArmysPaeon", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11602, "k_apae_anima", "rwom.tm_armyspaeon", null, null, "TM_ArmysPaeon", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11603, "k_mball_frugal", "rwom.tm_magesballad", null, null, "TM_MagesBallad", staminaRefund: 0.20f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11604, "k_mball_swift", "rwom.tm_magesballad", null, null, "TM_MagesBallad", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11605, "k_mball_ley", "rwom.tm_magesballad", null, null, "TM_MagesBallad", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, leyThreshold: 0.60f, leyStaminaRefund: 0.15f),

            new(11606, "k_wmin_frugal", "rwom.tm_wanderersminuet", null, null, "TM_WanderersMinuet", staminaRefund: 0.20f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11607, "k_wmin_swift", "rwom.tm_wanderersminuet", null, null, "TM_WanderersMinuet", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11608, "k_wmin_gale", "rwom.tm_wanderersminuet", null, null, "TM_WanderersMinuet", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11609, "k_nminn_pure", "rwom.tm_naturesminne", null, null, "TM_NaturesMinne", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11610, "k_nminn_swift", "rwom.tm_naturesminne", null, null, "TM_NaturesMinne", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11611, "k_nminn_anima", "rwom.tm_naturesminne", null, null, "TM_NaturesMinne", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11612, "k_empa_frugal", "rwom.tm_empyrealarrow", null, null, "TM_EmpyrealArrow", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11613, "k_empa_swift", "rwom.tm_empyrealarrow", null, null, "TM_EmpyrealArrow", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11614, "k_empa_anima", "rwom.tm_empyrealarrow", null, null, "TM_EmpyrealArrow", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11615, "k_swsng_frugal", "rwom.tm_swiftsong", null, null, "TM_Swiftsong", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11616, "k_swsng_swift", "rwom.tm_swiftsong", null, null, "TM_Swiftsong", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11617, "k_swsng_gale", "rwom.tm_swiftsong", null, null, "TM_Swiftsong", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11618, "k_misry_frugal", "rwom.tm_miserysend", null, null, "TM_MiserysEnd", staminaRefund: 0.04f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11619, "k_misry_swift", "rwom.tm_miserysend", null, null, "TM_MiserysEnd", staminaCostFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11620, "k_misry_void", "rwom.tm_miserysend", null, null, "TM_MiserysEnd", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11621, "k_bursht_heavy", "rwom.tm_burstshot", null, null, "TM_BurstShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11622, "k_bursht_swift", "rwom.tm_burstshot", null, null, "TM_BurstShot", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11623, "k_bursht_gale", "rwom.tm_burstshot", null, null, "TM_BurstShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11624, "k_apexa_heavy", "rwom.tm_apexarrow", null, null, "TM_ApexArrow", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11625, "k_apexa_wide", "rwom.tm_apexarrow", null, null, "TM_ApexArrow", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11626, "k_apexa_anima", "rwom.tm_apexarrow", null, null, "TM_ApexArrow", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11627, "k_draw_surge", "rwom.tm_draw", null, null, "TM_Draw", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11628, "k_draw_swift", "rwom.tm_draw", null, null, "TM_Draw", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11629, "k_draw_ley", "rwom.tm_draw", null, null, "TM_Draw", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            // Gambler card abilities (no staminaCost)
            new(11630, "k_spire_surge", "rwom.tm_thespire", null, null, "TM_TheSpire", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11631, "k_spire_swift", "rwom.tm_thespire", null, null, "TM_TheSpire", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11632, "k_spire_wild", "rwom.tm_thespire", null, null, "TM_TheSpire", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11633, "k_joker_surge", "rwom.tm_joker", null, null, "TM_Joker", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11634, "k_joker_swift", "rwom.tm_joker", null, null, "TM_Joker", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11635, "k_joker_void", "rwom.tm_joker", null, null, "TM_Joker", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11636, "k_vcard_surge", "rwom.tm_voidcard", null, null, "TM_VoidCard", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11637, "k_vcard_swift", "rwom.tm_voidcard", null, null, "TM_VoidCard", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11638, "k_vcard_void", "rwom.tm_voidcard", null, null, "TM_VoidCard", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11639, "k_tbole_firm", "rwom.tm_thebole", null, null, "TM_TheBole", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11640, "k_tbole_swift", "rwom.tm_thebole", null, null, "TM_TheBole", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11641, "k_tbole_anima", "rwom.tm_thebole", null, null, "TM_TheBole", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11642, "k_locr_heavy", "rwom.tm_lordofcrowns", null, null, "TM_LordOfCrowns", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11643, "k_locr_wide", "rwom.tm_lordofcrowns", null, null, "TM_LordOfCrowns", radiusFactor: 1.28f, staminaCostFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11644, "k_locr_necro", "rwom.tm_lordofcrowns", null, null, "TM_LordOfCrowns", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11645, "k_rroad_heavy", "rwom.tm_royalroad", null, null, "TM_RoyalRoad", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11646, "k_rroad_wide", "rwom.tm_royalroad", null, null, "TM_RoyalRoad", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11647, "k_rroad_ley", "rwom.tm_royalroad", null, null, "TM_RoyalRoad", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11648, "k_dblst_heavy", "rwom.tm_deckblast", null, null, "TM_DeckBlast", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11649, "k_dblst_wide", "rwom.tm_deckblast", null, null, "TM_DeckBlast", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11650, "k_dblst_wild", "rwom.tm_deckblast", null, null, "TM_DeckBlast", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11651, "k_jsht_heavy", "rwom.tm_jumpshot", null, null, "TM_JumpShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11652, "k_jsht_wide", "rwom.tm_jumpshot", null, null, "TM_JumpShot", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11653, "k_jsht_wild", "rwom.tm_jumpshot", null, null, "TM_JumpShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11654, "k_hrock_heavy", "rwom.tm_handheldrocket", null, null, "TM_HandheldRocket", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11655, "k_hrock_wide", "rwom.tm_handheldrocket", null, null, "TM_HandheldRocket", radiusFactor: 1.28f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11656, "k_hrock_wild", "rwom.tm_handheldrocket", null, null, "TM_HandheldRocket", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11657, "k_stifw_frugal", "rwom.tm_stiflingwinds", null, null, "TM_StiflingWinds", staminaRefund: 0.16f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11658, "k_stifw_swift", "rwom.tm_stiflingwinds", null, null, "TM_StiflingWinds", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11659, "k_stifw_void", "rwom.tm_stiflingwinds", null, null, "TM_StiflingWinds", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            // === Kure Might F4 (345..458 = 114 powers = 342 choices: 11660..12001) ===
            new(11660, "k_hcook_warm", "rwom.tm_homecooking", null, null, "TM_HomeCooking", staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11661, "k_hcook_swift", "rwom.tm_homecooking", null, null, "TM_HomeCooking", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11662, "k_hcook_anima", "rwom.tm_homecooking", null, null, "TM_HomeCooking", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11663, "k_mcook_frugal", "rwom.tm_medicinalcooking", null, null, "TM_MedicinalCooking", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11664, "k_mcook_swift", "rwom.tm_medicinalcooking", null, null, "TM_MedicinalCooking", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11665, "k_mcook_anima", "rwom.tm_medicinalcooking", null, null, "TM_MedicinalCooking", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11666, "k_hroast_warm", "rwom.tm_hunterroast", null, null, "TM_HunterRoast", staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11667, "k_hroast_swift", "rwom.tm_hunterroast", null, null, "TM_HunterRoast", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11668, "k_hroast_anima", "rwom.tm_hunterroast", null, null, "TM_HunterRoast", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11669, "k_coffee_perk", "rwom.tm_freshroastedcoffee", null, null, "TM_FreshRoastedCoffee", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11670, "k_coffee_swift", "rwom.tm_freshroastedcoffee", null, null, "TM_FreshRoastedCoffee", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11671, "k_coffee_ley", "rwom.tm_freshroastedcoffee", null, null, "TM_FreshRoastedCoffee", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11672, "k_sich_frugal", "rwom.tm_sichuanspice", null, null, "TM_SichuanSpice", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11673, "k_sich_swift", "rwom.tm_sichuanspice", null, null, "TM_SichuanSpice", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11674, "k_sich_wild", "rwom.tm_sichuanspice", null, null, "TM_SichuanSpice", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11675, "k_ktoss_frugal", "rwom.tm_knifetoss", null, null, "TM_KnifeToss", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11676, "k_ktoss_swift", "rwom.tm_knifetoss", null, null, "TM_KnifeToss", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11677, "k_ktoss_necro", "rwom.tm_knifetoss", null, null, "TM_KnifeToss", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11678, "k_scook_frugal", "rwom.tm_slowcooker", null, null, "TM_SlowCooker", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11679, "k_scook_swift", "rwom.tm_slowcooker", null, null, "TM_SlowCooker", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11680, "k_scook_wild", "rwom.tm_slowcooker", null, null, "TM_SlowCooker", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11681, "k_bpros_frugal", "rwom.tm_brazenprospector", null, null, "TM_BrazenProspector", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11682, "k_bpros_swift", "rwom.tm_brazenprospector", null, null, "TM_BrazenProspector", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11683, "k_bpros_wild", "rwom.tm_brazenprospector", null, null, "TM_BrazenProspector", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11684, "k_llant_frugal", "rwom.tm_luckylantern", null, null, "TM_LuckyLantern", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11685, "k_llant_swift", "rwom.tm_luckylantern", null, null, "TM_LuckyLantern", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11686, "k_llant_anima", "rwom.tm_luckylantern", null, null, "TM_LuckyLantern", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11687, "k_mexp_frugal", "rwom.tm_miningexplosive", null, null, "TM_MiningExplosive", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11688, "k_mexp_swift", "rwom.tm_miningexplosive", null, null, "TM_MiningExplosive", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11689, "k_mexp_wild", "rwom.tm_miningexplosive", null, null, "TM_MiningExplosive", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11690, "k_ssupp_frugal", "rwom.tm_structuresupport", null, null, "TM_StructureSupport", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11691, "k_ssupp_swift", "rwom.tm_structuresupport", null, null, "TM_StructureSupport", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11692, "k_ssupp_anima", "rwom.tm_structuresupport", null, null, "TM_StructureSupport", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f, aetherAtCaster: true),

            new(11693, "k_caltr_heavy", "rwom.tm_caltropsr", null, null, "TM_CaltropsR", damageFactor: 1.35f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11694, "k_caltr_wide", "rwom.tm_caltropsr", null, null, "TM_CaltropsR", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11695, "k_caltr_void", "rwom.tm_caltropsr", null, null, "TM_CaltropsR", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11696, "k_fsttr_scorch", "rwom.tm_firestarter", null, null, "TM_Firestarter", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11697, "k_fsttr_wide", "rwom.tm_firestarter", null, null, "TM_Firestarter", radiusFactor: 1.28f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11698, "k_fsttr_wild", "rwom.tm_firestarter", null, null, "TM_Firestarter", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11699, "k_pclean_heavy", "rwom.tm_pickclean", null, null, "TM_PickClean", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11700, "k_pclean_swift", "rwom.tm_pickclean", null, null, "TM_PickClean", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11701, "k_pclean_void", "rwom.tm_pickclean", null, null, "TM_PickClean", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11702, "k_calst_scorch", "rwom.tm_calidstrike", null, null, "TM_CalidStrike", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11703, "k_calst_swift", "rwom.tm_calidstrike", null, null, "TM_CalidStrike", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11704, "k_calst_wild", "rwom.tm_calidstrike", null, null, "TM_CalidStrike", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11705, "k_ambush_frugal", "rwom.tm_ambush", null, null, "TM_Ambush", staminaRefund: 0.22f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11706, "k_ambush_swift", "rwom.tm_ambush", null, null, "TM_Ambush", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11707, "k_ambush_void", "rwom.tm_ambush", null, null, "TM_Ambush", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f),

            new(11708, "k_ccol_frugal", "rwom.tm_collapsingcolumn", null, null, "TM_CollapsingColumn", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11709, "k_ccol_swift", "rwom.tm_collapsingcolumn", null, null, "TM_CollapsingColumn", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11710, "k_ccol_wild", "rwom.tm_collapsingcolumn", null, null, "TM_CollapsingColumn", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11711, "k_tomnt_frugal", "rwom.tm_truthofmountains", null, null, "TM_TruthOfMountains", staminaRefund: 0.16f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11712, "k_tomnt_swift", "rwom.tm_truthofmountains", null, null, "TM_TruthOfMountains", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11713, "k_tomnt_anima", "rwom.tm_truthofmountains", null, null, "TM_TruthOfMountains", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(11714, "k_rolgt_frugal", "rwom.tm_runeoflightning", null, null, "TM_RuneOfLightning", staminaRefund: 0.16f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11715, "k_rolgt_swift", "rwom.tm_runeoflightning", null, null, "TM_RuneOfLightning", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11716, "k_rolgt_wild", "rwom.tm_runeoflightning", null, null, "TM_RuneOfLightning", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(11717, "k_pchg_frugal", "rwom.tm_proximitycharge", null, null, "TM_ProximityCharge", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11718, "k_pchg_swift", "rwom.tm_proximitycharge", null, null, "TM_ProximityCharge", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11719, "k_pchg_wild", "rwom.tm_proximitycharge", null, null, "TM_ProximityCharge", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11720, "k_aptrp_frugal", "rwom.tm_ambusherpoisontrap", null, null, "TM_AmbusherPoisonTrap", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11721, "k_aptrp_swift", "rwom.tm_ambusherpoisontrap", null, null, "TM_AmbusherPoisonTrap", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11722, "k_aptrp_necro", "rwom.tm_ambusherpoisontrap", null, null, "TM_AmbusherPoisonTrap", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11723, "k_bigone_frugal", "rwom.tm_thebigone", null, null, "TM_TheBigOne", staminaRefund: 0.20f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11724, "k_bigone_swift", "rwom.tm_thebigone", null, null, "TM_TheBigOne", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11725, "k_bigone_wild", "rwom.tm_thebigone", null, null, "TM_TheBigOne", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 1.00f, aetherBurstStrength: 0.85f, aetherAtCaster: true),

            new(11726, "k_ambushc_frugal", "rwom.tm_ambushc", null, null, "TM_AmbushC", staminaRefund: 0.16f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11727, "k_ambushc_swift", "rwom.tm_ambushc", null, null, "TM_AmbushC", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11728, "k_ambushc_void", "rwom.tm_ambushc", null, null, "TM_AmbushC", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(11729, "k_mspirt_frugal", "rwom.tm_martialspirit", null, null, "TM_MartialSpirit", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11730, "k_mspirt_swift", "rwom.tm_martialspirit", null, null, "TM_MartialSpirit", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11731, "k_mspirt_anima", "rwom.tm_martialspirit", null, null, "TM_MartialSpirit", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11732, "k_dmost_heavy", "rwom.tm_demolisherstrike", null, null, "TM_DemolisherStrike", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11733, "k_dmost_swift", "rwom.tm_demolisherstrike", null, null, "TM_DemolisherStrike", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11734, "k_dmost_wild", "rwom.tm_demolisherstrike", null, null, "TM_DemolisherStrike", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            // Striker Chi abilities (no staminaCost)
            new(11735, "k_flup_scorch", "rwom.tm_flameuprising", null, null, "TM_FlameUprising", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11736, "k_flup_swift", "rwom.tm_flameuprising", null, null, "TM_FlameUprising", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11737, "k_flup_wild", "rwom.tm_flameuprising", null, null, "TM_FlameUprising", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11738, "k_lkick_volt", "rwom.tm_lightningkick", null, null, "TM_LightningKick", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11739, "k_lkick_swift", "rwom.tm_lightningkick", null, null, "TM_LightningKick", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11740, "k_lkick_wild", "rwom.tm_lightningkick", null, null, "TM_LightningKick", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11741, "k_tclap_heavy", "rwom.tm_thunderclap", null, null, "TM_Thunderclap", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11742, "k_tclap_wide", "rwom.tm_thunderclap", null, null, "TM_Thunderclap", radiusFactor: 1.25f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11743, "k_tclap_wild", "rwom.tm_thunderclap", null, null, "TM_Thunderclap", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11744, "k_dwave_heavy", "rwom.tm_destructionwave", null, null, "TM_DestructionWave", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11745, "k_dwave_wide", "rwom.tm_destructionwave", null, null, "TM_DestructionWave", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11746, "k_dwave_wild", "rwom.tm_destructionwave", null, null, "TM_DestructionWave", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11747, "k_broth_surge", "rwom.tm_brotherhood", null, null, "TM_Brotherhood", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11748, "k_broth_swift", "rwom.tm_brotherhood", null, null, "TM_Brotherhood", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11749, "k_broth_anima", "rwom.tm_brotherhood", null, null, "TM_Brotherhood", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11750, "k_hfist_surge", "rwom.tm_howlingfist", null, null, "TM_HowlingFist", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11751, "k_hfist_swift", "rwom.tm_howlingfist", null, null, "TM_HowlingFist", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11752, "k_hfist_gale", "rwom.tm_howlingfist", null, null, "TM_HowlingFist", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11753, "k_rbrk_heavy", "rwom.tm_rockbreaker", null, null, "TM_Rockbreaker", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11754, "k_rbrk_wide", "rwom.tm_rockbreaker", null, null, "TM_Rockbreaker", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11755, "k_rbrk_wild", "rwom.tm_rockbreaker", null, null, "TM_Rockbreaker", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11756, "k_lancet_frugal", "rwom.tm_lancet", null, null, "TM_Lancet", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11757, "k_lancet_swift", "rwom.tm_lancet", null, null, "TM_Lancet", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11758, "k_lancet_necro", "rwom.tm_lancet", null, null, "TM_Lancet", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            // Blossom Blader Bloom/Chi abilities (no staminaCost)
            new(11759, "k_hstng_surge", "rwom.tm_hornetsting", null, null, "TM_HornetSting", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11760, "k_hstng_swift", "rwom.tm_hornetsting", null, null, "TM_HornetSting", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11761, "k_hstng_necro", "rwom.tm_hornetsting", null, null, "TM_HornetSting", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11762, "k_darc_heavy", "rwom.tm_doublearc", null, null, "TM_DoubleArc", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11763, "k_darc_swift", "rwom.tm_doublearc", null, null, "TM_DoubleArc", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11764, "k_darc_necro", "rwom.tm_doublearc", null, null, "TM_DoubleArc", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11765, "k_gvine_heavy", "rwom.tm_graspingvines", null, null, "TM_GraspingVines", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11766, "k_gvine_swift", "rwom.tm_graspingvines", null, null, "TM_GraspingVines", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11767, "k_gvine_anima", "rwom.tm_graspingvines", null, null, "TM_GraspingVines", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11768, "k_fleaf_surge", "rwom.tm_floatingleaf", null, null, "TM_FloatingLeaf", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11769, "k_fleaf_swift", "rwom.tm_floatingleaf", null, null, "TM_FloatingLeaf", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11770, "k_fleaf_anima", "rwom.tm_floatingleaf", null, null, "TM_FloatingLeaf", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11771, "k_aswal_heavy", "rwom.tm_arcingswallow", null, null, "TM_ArcingSwallow", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11772, "k_aswal_wide", "rwom.tm_arcingswallow", null, null, "TM_ArcingSwallow", radiusFactor: 1.25f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11773, "k_aswal_gale", "rwom.tm_arcingswallow", null, null, "TM_ArcingSwallow", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11774, "k_vsurg_wide", "rwom.tm_vinesurge", null, null, "TM_VineSurge", radiusFactor: 1.20f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11775, "k_vsurg_swift", "rwom.tm_vinesurge", null, null, "TM_VineSurge", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11776, "k_vsurg_anima", "rwom.tm_vinesurge", null, null, "TM_VineSurge", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11777, "k_slife_surge", "rwom.tm_seedoflife", null, null, "TM_SeedOfLife", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11778, "k_slife_swift", "rwom.tm_seedoflife", null, null, "TM_SeedOfLife", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11779, "k_slife_anima", "rwom.tm_seedoflife", null, null, "TM_SeedOfLife", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11780, "k_bpch_surge", "rwom.tm_beltpouch", null, null, "TM_BeltPouch", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11781, "k_bpch_swift", "rwom.tm_beltpouch", null, null, "TM_BeltPouch", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11782, "k_bpch_anima", "rwom.tm_beltpouch", null, null, "TM_BeltPouch", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11783, "k_bstrm_frugal", "rwom.tm_bladestorm", null, null, "TM_Bladestorm", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11784, "k_bstrm_swift", "rwom.tm_bladestorm", null, null, "TM_Bladestorm", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11785, "k_bstrm_gale", "rwom.tm_bladestorm", null, null, "TM_Bladestorm", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11786, "k_flnlf_surge", "rwom.tm_fallenleaf", null, null, "TM_FallenLeaf", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11787, "k_flnlf_swift", "rwom.tm_fallenleaf", null, null, "TM_FallenLeaf", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11788, "k_flnlf_gale", "rwom.tm_fallenleaf", null, null, "TM_FallenLeaf", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11789, "k_rmpot_surge", "rwom.tm_refinedmanapotion", null, null, "TM_RefinedManaPotion", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11790, "k_rmpot_swift", "rwom.tm_refinedmanapotion", null, null, "TM_RefinedManaPotion", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11791, "k_rmpot_ley", "rwom.tm_refinedmanapotion", null, null, "TM_RefinedManaPotion", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11792, "k_cplant_frugal", "rwom.tm_consumeplant", null, null, "TM_ConsumePlant", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11793, "k_cplant_swift", "rwom.tm_consumeplant", null, null, "TM_ConsumePlant", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11794, "k_cplant_necro", "rwom.tm_consumeplant", null, null, "TM_ConsumePlant", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11795, "k_cbldg_frugal", "rwom.tm_consumebuilding", null, null, "TM_ConsumeBuilding", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11796, "k_cbldg_swift", "rwom.tm_consumebuilding", null, null, "TM_ConsumeBuilding", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11797, "k_cbldg_necro", "rwom.tm_consumebuilding", null, null, "TM_ConsumeBuilding", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            // Ravenous Acidosis abilities (no staminaCost)
            new(11798, "k_digst_surge", "rwom.tm_digest", null, null, "TM_Digest", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11799, "k_digst_swift", "rwom.tm_digest", null, null, "TM_Digest", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11800, "k_digst_necro", "rwom.tm_digest", null, null, "TM_Digest", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11801, "k_regur_surge", "rwom.tm_regurgitate", null, null, "TM_Regurgitate", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11802, "k_regur_swift", "rwom.tm_regurgitate", null, null, "TM_Regurgitate", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11803, "k_regur_necro", "rwom.tm_regurgitate", null, null, "TM_Regurgitate", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11804, "k_liqf_surge", "rwom.tm_liquefy", null, null, "TM_Liquefy", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11805, "k_liqf_swift", "rwom.tm_liquefy", null, null, "TM_Liquefy", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11806, "k_liqf_necro", "rwom.tm_liquefy", null, null, "TM_Liquefy", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11807, "k_cspit_heavy", "rwom.tm_causticspittle", null, null, "TM_CausticSpittle", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11808, "k_cspit_wide", "rwom.tm_causticspittle", null, null, "TM_CausticSpittle", radiusFactor: 1.25f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11809, "k_cspit_necro", "rwom.tm_causticspittle", null, null, "TM_CausticSpittle", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11810, "k_2stom_surge", "rwom.tm_secondstomach", null, null, "TM_SecondStomach", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11811, "k_2stom_swift", "rwom.tm_secondstomach", null, null, "TM_SecondStomach", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11812, "k_2stom_necro", "rwom.tm_secondstomach", null, null, "TM_SecondStomach", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11813, "k_lart_heavy", "rwom.tm_livingartillery", null, null, "TM_LivingArtillery", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11814, "k_lart_wide", "rwom.tm_livingartillery", null, null, "TM_LivingArtillery", radiusFactor: 1.22f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11815, "k_lart_necro", "rwom.tm_livingartillery", null, null, "TM_LivingArtillery", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f),

            new(11816, "k_toglut_surge", "rwom.tm_throneofgluttony", null, null, "TM_ThroneOfGluttony", staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11817, "k_toglut_swift", "rwom.tm_throneofgluttony", null, null, "TM_ThroneOfGluttony", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11818, "k_toglut_necro", "rwom.tm_throneofgluttony", null, null, "TM_ThroneOfGluttony", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11819, "k_eaps_heavy", "rwom.tm_eapshell", null, null, "TM_EAPShell", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11820, "k_eaps_swift", "rwom.tm_eapshell", null, null, "TM_EAPShell", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11821, "k_eaps_void", "rwom.tm_eapshell", null, null, "TM_EAPShell", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11822, "k_fshotm_heavy", "rwom.tm_fragmentationshot", null, null, "TM_FragmentationShot", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11823, "k_fshotm_wide", "rwom.tm_fragmentationshot", null, null, "TM_FragmentationShot", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11824, "k_fshotm_wild", "rwom.tm_fragmentationshot", null, null, "TM_FragmentationShot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11825, "k_strsh_heavy", "rwom.tm_starshot", null, null, "TM_Starshot", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11826, "k_strsh_wide", "rwom.tm_starshot", null, null, "TM_Starshot", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11827, "k_strsh_wild", "rwom.tm_starshot", null, null, "TM_Starshot", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11828, "k_dstab_frugal", "rwom.tm_destabilizer", null, null, "TM_Destabilizer", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11829, "k_dstab_swift", "rwom.tm_destabilizer", null, null, "TM_Destabilizer", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11830, "k_dstab_void", "rwom.tm_destabilizer", null, null, "TM_Destabilizer", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11831, "k_hkshtb_frugal", "rwom.tm_hookshotb", null, null, "TM_HookshotB", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11832, "k_hkshtb_swift", "rwom.tm_hookshotb", null, null, "TM_HookshotB", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11833, "k_hkshtb_gale", "rwom.tm_hookshotb", null, null, "TM_HookshotB", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            // Mech Hunter Nanite Bullet abilities (no staminaCost)
            new(11834, "k_nbull_heavy", "rwom.tm_nanitebullet", null, null, "TM_NaniteBullet", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11835, "k_nbull_swift", "rwom.tm_nanitebullet", null, null, "TM_NaniteBullet", cooldownFactor: 0.70f, staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11836, "k_nbull_void", "rwom.tm_nanitebullet", null, null, "TM_NaniteBullet", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11837, "k_blkpwd_heavy", "rwom.tm_blackpowder", null, null, "TM_Blackpowder", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11838, "k_blkpwd_wide", "rwom.tm_blackpowder", null, null, "TM_Blackpowder", radiusFactor: 1.25f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11839, "k_blkpwd_wild", "rwom.tm_blackpowder", null, null, "TM_Blackpowder", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f, aetherAtCaster: true),

            new(11840, "k_fsalvo_surge", "rwom.tm_finalsalvo", null, null, "TM_FinalSalvo", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11841, "k_fsalvo_swift", "rwom.tm_finalsalvo", null, null, "TM_FinalSalvo", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11842, "k_fsalvo_wild", "rwom.tm_finalsalvo", null, null, "TM_FinalSalvo", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f, aetherAtCaster: true),

            new(11843, "k_oemp_heavy", "rwom.tm_orbitalemp", null, null, "TM_OrbitalEMP", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11844, "k_oemp_wide", "rwom.tm_orbitalemp", null, null, "TM_OrbitalEMP", radiusFactor: 1.18f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11845, "k_oemp_wild", "rwom.tm_orbitalemp", null, null, "TM_OrbitalEMP", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 1.00f, aetherBurstStrength: 0.85f),

            new(11846, "k_qreld_frugal", "rwom.tm_quickreload", null, null, "TM_QuickReload", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11847, "k_qreld_swift", "rwom.tm_quickreload", null, null, "TM_QuickReload", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11848, "k_qreld_gale", "rwom.tm_quickreload", null, null, "TM_QuickReload", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11849, "k_tdive_frugal", "rwom.tm_tacticaldive", null, null, "TM_TacticalDive", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11850, "k_tdive_swift", "rwom.tm_tacticaldive", null, null, "TM_TacticalDive", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11851, "k_tdive_gale", "rwom.tm_tacticaldive", null, null, "TM_TacticalDive", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11852, "k_ggren_heavy", "rwom.tm_gasgrenade", null, null, "TM_GasGrenade", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11853, "k_ggren_wide", "rwom.tm_gasgrenade", null, null, "TM_GasGrenade", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11854, "k_ggren_necro", "rwom.tm_gasgrenade", null, null, "TM_GasGrenade", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            // Gunslinger Shell abilities (no staminaCost)
            new(11855, "k_fmj_surge", "rwom.tm_fullmetaljacket", null, null, "TM_FullMetalJacket", staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11856, "k_fmj_swift", "rwom.tm_fullmetaljacket", null, null, "TM_FullMetalJacket", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11857, "k_fmj_void", "rwom.tm_fullmetaljacket", null, null, "TM_FullMetalJacket", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11858, "k_volley_heavy", "rwom.tm_volley", null, null, "TM_Volley", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11859, "k_volley_swift", "rwom.tm_volley", null, null, "TM_Volley", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11860, "k_volley_wild", "rwom.tm_volley", null, null, "TM_Volley", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11861, "k_bstrmg_heavy", "rwom.tm_bulletstorm", null, null, "TM_Bulletstorm", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11862, "k_bstrmg_swift", "rwom.tm_bulletstorm", null, null, "TM_Bulletstorm", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11863, "k_bstrmg_void", "rwom.tm_bulletstorm", null, null, "TM_Bulletstorm", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11864, "k_bzone_heavy", "rwom.tm_blastingzone", null, null, "TM_BlastingZone", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11865, "k_bzone_swift", "rwom.tm_blastingzone", null, null, "TM_BlastingZone", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11866, "k_bzone_wild", "rwom.tm_blastingzone", null, null, "TM_BlastingZone", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11867, "k_cfire_frugal", "rwom.tm_coverfire", null, null, "TM_CoverFire", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11868, "k_cfire_swift", "rwom.tm_coverfire", null, null, "TM_CoverFire", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11869, "k_cfire_wild", "rwom.tm_coverfire", null, null, "TM_CoverFire", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11870, "k_nseek_frugal", "rwom.tm_nanoseeker", null, null, "TM_Nanoseeker", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11871, "k_nseek_swift", "rwom.tm_nanoseeker", null, null, "TM_Nanoseeker", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11872, "k_nseek_void", "rwom.tm_nanoseeker", null, null, "TM_Nanoseeker", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11873, "k_gflm_scorch", "rwom.tm_gunflame", null, null, "TM_Gunflame", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11874, "k_gflm_wide", "rwom.tm_gunflame", null, null, "TM_Gunflame", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11875, "k_gflm_wild", "rwom.tm_gunflame", null, null, "TM_Gunflame", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11876, "k_brkstp_surge", "rwom.tm_breakstep", null, null, "TM_Breakstep", staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11877, "k_brkstp_swift", "rwom.tm_breakstep", null, null, "TM_Breakstep", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11878, "k_brkstp_gale", "rwom.tm_breakstep", null, null, "TM_Breakstep", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f),

            new(11879, "k_brchfr_heavy", "rwom.tm_breachfire", null, null, "TM_Breachfire", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11880, "k_brchfr_wide", "rwom.tm_breachfire", null, null, "TM_Breachfire", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11881, "k_brchfr_wild", "rwom.tm_breachfire", null, null, "TM_Breachfire", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11882, "k_todc_surge", "rwom.tm_touchofdeathc", null, null, "TM_TouchOfDeathC", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11883, "k_todc_swift", "rwom.tm_touchofdeathc", null, null, "TM_TouchOfDeathC", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11884, "k_todc_necro", "rwom.tm_touchofdeathc", null, null, "TM_TouchOfDeathC", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11885, "k_serenc_calm", "rwom.tm_serenityc", null, null, "TM_SerenityC", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11886, "k_serenc_swift", "rwom.tm_serenityc", null, null, "TM_SerenityC", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11887, "k_serenc_anima", "rwom.tm_serenityc", null, null, "TM_SerenityC", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(11888, "k_fawc_frugal", "rwom.tm_fireatwillc", null, null, "TM_FireAtWillC", staminaRefund: 0.18f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11889, "k_fawc_swift", "rwom.tm_fireatwillc", null, null, "TM_FireAtWillC", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11890, "k_fawc_wild", "rwom.tm_fireatwillc", null, null, "TM_FireAtWillC", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11891, "k_provkc_frugal", "rwom.tm_provokec", null, null, "TM_ProvokeC", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11892, "k_provkc_swift", "rwom.tm_provokec", null, null, "TM_ProvokeC", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11893, "k_provkc_void", "rwom.tm_provokec", null, null, "TM_ProvokeC", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11894, "k_dnegc_frugal", "rwom.tm_diplomaticnegotiationsc", null, null, "TM_DiplomaticNegotiationsC", staminaRefund: 0.22f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11895, "k_dnegc_swift", "rwom.tm_diplomaticnegotiationsc", null, null, "TM_DiplomaticNegotiationsC", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11896, "k_dnegc_anima", "rwom.tm_diplomaticnegotiationsc", null, null, "TM_DiplomaticNegotiationsC", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11897, "k_hastec_frugal", "rwom.tm_hastec", null, null, "TM_HasteC", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11898, "k_hastec_swift", "rwom.tm_hastec", null, null, "TM_HasteC", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11899, "k_hastec_wild", "rwom.tm_hastec", null, null, "TM_HasteC", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            // Shadowbringer Hate abilities (no staminaCost)
            new(11900, "k_shroud_firm", "rwom.tm_shroudb", null, null, "TM_ShroudB", staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11901, "k_shroud_drain", "rwom.tm_shroudb", null, null, "TM_ShroudB", aetherConsume: 0.10f, staminaRefund: 0.06f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11902, "k_shroud_necro", "rwom.tm_shroudb", null, null, "TM_ShroudB", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11903, "k_cspitb_heavy", "rwom.tm_carveandspit", null, null, "TM_CarveAndSpit", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11904, "k_cspitb_swift", "rwom.tm_carveandspit", null, null, "TM_CarveAndSpit", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11905, "k_cspitb_necro", "rwom.tm_carveandspit", null, null, "TM_CarveAndSpit", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11906, "k_unmend_surge", "rwom.tm_unmend", null, null, "TM_Unmend", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11907, "k_unmend_swift", "rwom.tm_unmend", null, null, "TM_Unmend", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11908, "k_unmend_necro", "rwom.tm_unmend", null, null, "TM_Unmend", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11909, "k_seatr_surge", "rwom.tm_souleater", null, null, "TM_Souleater", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11910, "k_seatr_swift", "rwom.tm_souleater", null, null, "TM_Souleater", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11911, "k_seatr_necro", "rwom.tm_souleater", null, null, "TM_Souleater", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11912, "k_plunge_heavy", "rwom.tm_plunge", null, null, "TM_Plunge", damageFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11913, "k_plunge_wide", "rwom.tm_plunge", null, null, "TM_Plunge", radiusFactor: 1.28f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11914, "k_plunge_necro", "rwom.tm_plunge", null, null, "TM_Plunge", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11915, "k_bweap_surge", "rwom.tm_bloodweapon", null, null, "TM_BloodWeapon", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11916, "k_bweap_swift", "rwom.tm_bloodweapon", null, null, "TM_BloodWeapon", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11917, "k_bweap_necro", "rwom.tm_bloodweapon", null, null, "TM_BloodWeapon", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11918, "k_syphs_heavy", "rwom.tm_syphonstrike", null, null, "TM_SyphonStrike", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11919, "k_syphs_wide", "rwom.tm_syphonstrike", null, null, "TM_SyphonStrike", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11920, "k_syphs_necro", "rwom.tm_syphonstrike", null, null, "TM_SyphonStrike", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f),

            new(11921, "k_ldead_firm", "rwom.tm_livingdead", null, null, "TM_LivingDead", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11922, "k_ldead_swift", "rwom.tm_livingdead", null, null, "TM_LivingDead", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11923, "k_ldead_necro", "rwom.tm_livingdead", null, null, "TM_LivingDead", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.80f, aetherBurstStrength: 0.76f, aetherAtCaster: true),

            new(11924, "k_quiet_wide", "rwom.tm_quietus", null, null, "TM_Quietus", radiusFactor: 1.30f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11925, "k_quiet_swift", "rwom.tm_quietus", null, null, "TM_Quietus", cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11926, "k_quiet_necro", "rwom.tm_quietus", null, null, "TM_Quietus", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(11927, "k_rfist_frugal", "rwom.tm_rockfist", null, null, "TM_RockFist", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11928, "k_rfist_swift", "rwom.tm_rockfist", null, null, "TM_RockFist", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11929, "k_rfist_wild", "rwom.tm_rockfist", null, null, "TM_RockFist", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11930, "k_geart_frugal", "rwom.tm_graspingearth", null, null, "TM_GraspingEarth", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11931, "k_geart_swift", "rwom.tm_graspingearth", null, null, "TM_GraspingEarth", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11932, "k_geart_wild", "rwom.tm_graspingearth", null, null, "TM_GraspingEarth", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),

            new(11933, "k_erush_wide", "rwom.tm_earthenrush", null, null, "TM_EarthenRush", radiusFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11934, "k_erush_swift", "rwom.tm_earthenrush", null, null, "TM_EarthenRush", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11935, "k_erush_anima", "rwom.tm_earthenrush", null, null, "TM_EarthenRush", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11936, "k_aoert_firm", "rwom.tm_armorofearth", null, null, "TM_ArmorOfEarth", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11937, "k_aoert_swift", "rwom.tm_armorofearth", null, null, "TM_ArmorOfEarth", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11938, "k_aoert_anima", "rwom.tm_armorofearth", null, null, "TM_ArmorOfEarth", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11939, "k_mshld_firm", "rwom.tm_magneticshield", null, null, "TM_MagneticShield", staminaRefund: 0.04f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11940, "k_mshld_swift", "rwom.tm_magneticshield", null, null, "TM_MagneticShield", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11941, "k_mshld_wild", "rwom.tm_magneticshield", null, null, "TM_MagneticShield", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 1, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11942, "k_mgelc_frugal", "rwom.tm_medigelc", null, null, "TM_MedigelC", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11943, "k_mgelc_swift", "rwom.tm_medigelc", null, null, "TM_MedigelC", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11944, "k_mgelc_anima", "rwom.tm_medigelc", null, null, "TM_MedigelC", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            // Chempunk Rot abilities (mixed)
            new(11945, "k_vexh_surge", "rwom.tm_ventexhaust", null, null, "TM_VentExhaust", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11946, "k_vexh_swift", "rwom.tm_ventexhaust", null, null, "TM_VentExhaust", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11947, "k_vexh_necro", "rwom.tm_ventexhaust", null, null, "TM_VentExhaust", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f, aetherAtCaster: true),

            new(11948, "k_inj_heavy", "rwom.tm_injection", null, null, "TM_Injection", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11949, "k_inj_swift", "rwom.tm_injection", null, null, "TM_Injection", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11950, "k_inj_necro", "rwom.tm_injection", null, null, "TM_Injection", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11951, "k_mhook_frugal", "rwom.tm_meathook", null, null, "TM_MeatHook", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11952, "k_mhook_swift", "rwom.tm_meathook", null, null, "TM_MeatHook", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11953, "k_mhook_necro", "rwom.tm_meathook", null, null, "TM_MeatHook", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11954, "k_fumig_heavy", "rwom.tm_fumigate", null, null, "TM_Fumigate", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11955, "k_fumig_wide", "rwom.tm_fumigate", null, null, "TM_Fumigate", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11956, "k_fumig_necro", "rwom.tm_fumigate", null, null, "TM_Fumigate", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.75f, aetherBurstStrength: 0.74f, aetherAtCaster: true),

            new(11957, "k_tbarr_frugal", "rwom.tm_toxicbarrage", null, null, "TM_ToxicBarrage", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11958, "k_tbarr_swift", "rwom.tm_toxicbarrage", null, null, "TM_ToxicBarrage", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11959, "k_tbarr_necro", "rwom.tm_toxicbarrage", null, null, "TM_ToxicBarrage", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.65f, aetherBurstStrength: 0.70f),

            new(11960, "k_gcan_heavy", "rwom.tm_gascannon", null, null, "TM_GasCannon", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11961, "k_gcan_wide", "rwom.tm_gascannon", null, null, "TM_GasCannon", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11962, "k_gcan_necro", "rwom.tm_gascannon", null, null, "TM_GasCannon", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.70f, aetherBurstStrength: 0.72f),

            new(11963, "k_cchg_heavy_ch", "rwom.tm_chemcharge", null, null, "TM_ChemCharge", damageFactor: 1.28f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11964, "k_cchg_wide_ch", "rwom.tm_chemcharge", null, null, "TM_ChemCharge", radiusFactor: 1.25f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11965, "k_cchg_necro_ch", "rwom.tm_chemcharge", null, null, "TM_ChemCharge", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(11966, "k_shim_frugal", "rwom.tm_shimmer", null, null, "TM_Shimmer", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11967, "k_shim_swift", "rwom.tm_shimmer", null, null, "TM_Shimmer", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11968, "k_shim_necro", "rwom.tm_shimmer", null, null, "TM_Shimmer", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11969, "k_qvent_surge", "rwom.tm_quickvent", null, null, "TM_QuickVent", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11970, "k_qvent_swift", "rwom.tm_quickvent", null, null, "TM_QuickVent", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11971, "k_qvent_necro", "rwom.tm_quickvent", null, null, "TM_QuickVent", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, aetherAtCaster: true),

            new(11972, "k_regul_surge", "rwom.tm_regulator", null, null, "TM_Regulator", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11973, "k_regul_swift", "rwom.tm_regulator", null, null, "TM_Regulator", cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11974, "k_regul_anima", "rwom.tm_regulator", null, null, "TM_Regulator", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11975, "k_noxbl_heavy", "rwom.tm_noxiousblast", null, null, "TM_NoxiousBlast", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11976, "k_noxbl_wide", "rwom.tm_noxiousblast", null, null, "TM_NoxiousBlast", radiusFactor: 1.22f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11977, "k_noxbl_necro", "rwom.tm_noxiousblast", null, null, "TM_NoxiousBlast", damageFactor: 1.12f, isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f, aetherAtCaster: true),

            new(11978, "k_juggr_firm", "rwom.tm_juggernaut", null, null, "TM_Juggernaut", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11979, "k_juggr_swift", "rwom.tm_juggernaut", null, null, "TM_Juggernaut", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11980, "k_juggr_necro", "rwom.tm_juggernaut", null, null, "TM_Juggernaut", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.85f, aetherBurstStrength: 0.78f, aetherAtCaster: true),

            // Explorer / Misc
            new(11981, "k_rolgt_exp_f", "rwom.tm_ritualoflight", null, null, "TM_RitualOfLight", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11982, "k_rolgt_exp_s", "rwom.tm_ritualoflight", null, null, "TM_RitualOfLight", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11983, "k_rolgt_exp_a", "rwom.tm_ritualoflight", null, null, "TM_RitualOfLight", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11984, "k_cure_frugal", "rwom.tm_cure", null, null, "TM_Cure", staminaRefund: 0.14f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11985, "k_cure_swift", "rwom.tm_cure", null, null, "TM_Cure", staminaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11986, "k_cure_anima", "rwom.tm_cure", null, null, "TM_Cure", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11987, "k_rodrk_frugal", "rwom.tm_ritualofdarkness", null, null, "TM_RitualOfDarkness", staminaRefund: 0.12f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11988, "k_rodrk_drain", "rwom.tm_ritualofdarkness", null, null, "TM_RitualOfDarkness", staminaCostFactor: 0.75f, aetherConsume: 0.10f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11989, "k_rodrk_necro", "rwom.tm_ritualofdarkness", null, null, "TM_RitualOfDarkness", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 0, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f, aetherAtCaster: true),

            new(11990, "k_srush_frugal", "rwom.tm_shadowrush", null, null, "TM_ShadowRush", staminaRefund: 0.10f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11991, "k_srush_swift", "rwom.tm_shadowrush", null, null, "TM_ShadowRush", staminaCostFactor: 0.75f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11992, "k_srush_void", "rwom.tm_shadowrush", null, null, "TM_ShadowRush", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f, aetherAtCaster: true),

            new(11993, "k_forag_ease", "rwom.tm_forage", null, null, "TM_Forage", staminaRefund: 0.05f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11994, "k_forag_swift", "rwom.tm_forage", null, null, "TM_Forage", cooldownFactor: 0.70f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11995, "k_forag_anima", "rwom.tm_forage", null, null, "TM_Forage", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.45f, aetherBurstStrength: 0.60f, aetherAtCaster: true),

            new(11996, "k_sdrop_heavy", "rwom.tm_supplydrop", null, null, "TM_SupplyDrop", damageFactor: 1.25f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(11997, "k_sdrop_wide", "rwom.tm_supplydrop", null, null, "TM_SupplyDrop", radiusFactor: 1.25f, cooldownFactor: 0.75f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(11998, "k_sdrop_anima", "rwom.tm_supplydrop", null, null, "TM_SupplyDrop", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            new(11999, "k_caltr2_heavy", "rwom.tm_caltrops", null, null, "TM_Caltrops", damageFactor: 1.35f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(12000, "k_caltr2_wide", "rwom.tm_caltrops", null, null, "TM_Caltrops", radiusFactor: 1.25f, cooldownFactor: 0.78f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(12001, "k_caltr2_void", "rwom.tm_caltrops", null, null, "TM_Caltrops", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f),

            // Kure Might TM_Shadowstep (distinct from RWoM DemonKin TM_ShadowStep by exact Ordinal casing)
            new(12002, "k_kshstep_frugal", "rwom.tm_kureshstep", null, null, "TM_Shadowstep", staminaRefund: 0.08f, isUniversal: true, domain: D.Might, branch: B.Classic),
            new(12003, "k_kshstep_swift", "rwom.tm_kureshstep", null, null, "TM_Shadowstep", staminaCostFactor: 0.78f, cooldownFactor: 0.72f, isUniversal: true, domain: D.Might, branch: B.Tactical),
            new(12004, "k_kshstep_void", "rwom.tm_kureshstep", null, null, "TM_Shadowstep", isAetherBranch: true, isUniversal: true, domain: D.Might, branch: B.Aether, aetherBurstSlot: 3, aetherBurstAmount: 0.50f, aetherBurstStrength: 0.62f),
        };
    }
}
