using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace BanditSizeControl
{
    public class SubModule : MBSubModuleBase
    {
        private bool _initialized;

        public static float LastMultiplier = 1f;

        public static string LastDynamicDescription = null;

        public static string LastLimitDescription = null;

        public static float CapMultiplier = 0f;

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();
            if (_initialized)
            {
                return;
            }
            _initialized = true;
            try
            {
                Harmony harmony = new Harmony("BanditSizeControl");
                harmony.Patch(
                    AccessTools.Method(typeof(MobileParty), "FillPartyStacks", new[] { typeof(TaleWorlds.CampaignSystem.Party.PartyTemplateObject), typeof(int) }),
                    prefix: new HarmonyMethod(typeof(HarmonyPatches), nameof(HarmonyPatches.FillPartyStacksPrefix)),
                    postfix: new HarmonyMethod(typeof(HarmonyPatches), nameof(HarmonyPatches.FillPartyStacksPostfix)),
                    transpiler: new HarmonyMethod(typeof(HarmonyPatches), nameof(HarmonyPatches.FillPartyStacksTranspiler)));
            }
            catch (Exception ex)
            {
                FileLog.Log("BanditSizeControl: Harmony patch failed. " + ex);
            }
        }

        /// <summary>
        /// Called by the transpiler at runtime for every bandit troop stack.
        /// Reads the live MCM value so changes apply to the next spawned bandit party immediately.
        /// </summary>
        public static float GetBanditSizeMultiplier()
        {
            float mult = 1f;
            LastDynamicDescription = null;
            LastLimitDescription = null;
            try
            {
                MCMSettings settings = MCMSettings.Instance;
                if (settings != null)
                {
                    bool dynamic = settings.UseDynamicScaling && settings.DynamicMode != null;
                    if (dynamic)
                    {
                        int mode = settings.DynamicMode.SelectedIndex;
                        mult = 1f;
                        if (mode == 1)
                        {
                            float renown = GetRenown();
                            float coeffPct = Math.Max(0f, settings.RenownCoefficient);
                            mult = 1f + renown * (coeffPct / 100f);
                            LastDynamicDescription = BuildDynamicDetail(settings.DynamicMode.SelectedValue, renown, coeffPct, mult);
                        }
                        else if (mode == 2)
                        {
                            float size = GetPartySize();
                            float coeffPct = Math.Max(0f, settings.SizeCoefficient);
                            mult = 1f + size * (coeffPct / 100f);
                            LastDynamicDescription = BuildDynamicDetail(settings.DynamicMode.SelectedValue, size, coeffPct, mult);
                        }
                        if (settings.UseMultiplierLimits)
                        {
                            float min = Math.Min(settings.DynamicMinMultiplier, settings.DynamicMaxMultiplier);
                            float max = Math.Max(settings.DynamicMinMultiplier, settings.DynamicMaxMultiplier);
                            float clamped = Math.Max(min, Math.Min(max, mult));
                            if (Math.Abs(clamped - mult) > 0.0001f)
                            {
                                LastLimitDescription = BuildLimitDetail(min, max, clamped);
                            }
                            mult = clamped;
                        }
                        else if (mult <= 0f)
                        {
                            mult = 0.1f;
                        }
                    }
                    else
                    {
                        mult = Math.Max(1f, settings.BanditSizeMultiplier);
                    }
                }
            }
            catch
            {
                mult = 1f;
            }
            if (CapMultiplier > 0f && mult > CapMultiplier)
            {
                mult = CapMultiplier;
                LastLimitDescription = (LastLimitDescription == null ? string.Empty : LastLimitDescription + " ") + BuildCapDetail(CapMultiplier);
            }
            LastMultiplier = (float)Math.Round(mult, 2);
            return (float)Math.Round(mult, 2);
        }

        private static string BuildLimitDetail(float min, float max, float mult)
        {
            try
            {
                TextObject detail = new TextObject("{=bsc_limits_msg} (clamped by min/max {MIN}-{MAX} to {MULT})");
                detail.SetTextVariable("MIN", min.ToString("0.##"));
                detail.SetTextVariable("MAX", max.ToString("0.##"));
                detail.SetTextVariable("MULT", mult.ToString("0.##"));
                return detail.ToString();
            }
            catch
            {
                return null;
            }
        }

        private static string BuildCapDetail(float cap)
        {
            try
            {
                TextObject detail = new TextObject("{=bsc_cap_msg} (exceeded cap, multiplier limited to {CAP})");
                detail.SetTextVariable("CAP", cap.ToString("0.##"));
                return detail.ToString();
            }
            catch
            {
                return null;
            }
        }

        private static string BuildDynamicDetail(string modeRaw, float metric, float coeffPct, float mult)
        {
            try
            {
                TextObject mode = new TextObject(modeRaw);
                TextObject detail = new TextObject("{=bsc_dyn_detail} ({MODE}: {VALUE} x {COEFF}% -> multiplier {MULT})");
                detail.SetTextVariable("MODE", mode.ToString());
                detail.SetTextVariable("VALUE", metric.ToString("0.#"));
                detail.SetTextVariable("COEFF", coeffPct.ToString("0.#"));
                detail.SetTextVariable("MULT", mult.ToString("0.##"));
                return detail.ToString();
            }
            catch
            {
                return null;
            }
        }

        private static float GetRenown()
        {
            try
            {
                if (Campaign.Current != null && Clan.PlayerClan != null)
                {
                    return Clan.PlayerClan.Renown;
                }
            }
            catch
            {
            }
            return 0f;
        }

        private static float GetPartySize()
        {
            try
            {
                if (MobileParty.MainParty != null && MobileParty.MainParty.MemberRoster != null)
                {
                    return MobileParty.MainParty.MemberRoster.TotalManCount;
                }
            }
            catch
            {
            }
            return 0f;
        }
    }
}
