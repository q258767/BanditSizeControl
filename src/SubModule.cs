using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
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

        public static MobileParty CurrentParty = null;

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
                    AccessTools.Method(typeof(TaleWorlds.CampaignSystem.GameComponents.DefaultPartySizeLimitModel), "FindAppropriateInitialRosterForMobileParty", new[] { typeof(MobileParty), typeof(TaleWorlds.CampaignSystem.Party.PartyTemplateObject) }),
                    prefix: new HarmonyMethod(typeof(HarmonyPatches), nameof(HarmonyPatches.InitializeRosterPrefix)),
                    postfix: new HarmonyMethod(typeof(HarmonyPatches), nameof(HarmonyPatches.InitializeRosterPostfix)),
                    transpiler: new HarmonyMethod(typeof(HarmonyPatches), nameof(HarmonyPatches.InitializeRosterTranspiler)));
            }
            catch (Exception ex)
            {
                FileLog.Log("BanditSizeControl: Harmony patch failed. " + ex);
            }
        }

        protected override void OnGameStart(Game game, IGameStarter starterObject)
        {
            base.OnGameStart(game, starterObject);
            try
            {
                if (starterObject is CampaignGameStarter campaignGameStarter)
                {
                    campaignGameStarter.AddBehavior(new EncounterAdjustBehavior());
                }
            }
            catch (Exception ex)
            {
                FileLog.Log("BanditSizeControl: failed to add encounter adjust behavior. " + ex);
            }
        }

        /// <summary>
        /// Scales the given party's member roster so its total size is multiplied by the factor.
        /// Applied to the party currently being encountered (not at spawn time).
        /// </summary>
        public static void ScalePartyRoster(MobileParty party, float multiplier)
        {
            try
            {
                if (party == null || party.MemberRoster == null)
                {
                    return;
                }

                float finalMultiplier = multiplier;
                MCMSettings settings = MCMSettings.Instance;
                float limit = settings != null ? settings.MaxPartySizeLimit : 0f;
                if (limit > 0f)
                {
                    int current = party.MemberRoster.TotalManCount;
                    if (current * finalMultiplier > limit)
                    {
                        finalMultiplier = limit / Math.Max(1, current);
                    }
                }

                TroopRoster roster = party.MemberRoster;

                List<TroopRosterElement> elements = new List<TroopRosterElement>();
                for (int i = 0; i < roster.Count; i++)
                {
                    TroopRosterElement element = roster.GetElementCopyAtIndex(i);
                    if (element.Character == null)
                    {
                        continue;
                    }
                    elements.Add(element);
                }

                roster.Clear();

                foreach (TroopRosterElement element in elements)
                {
                    CharacterObject character = element.Character;
                    if (character.IsHero)
                    {
                        roster.AddToCounts(character, 1, false, 0, element.Xp, true, -1);
                        continue;
                    }

                    int healthy = element.Number - element.WoundedNumber;
                    int wounded = element.WoundedNumber;
                    int newHealthy = (int)Math.Round(healthy * finalMultiplier);
                    int newWounded = (int)Math.Round(wounded * finalMultiplier);
                    if (newHealthy + newWounded <= 0)
                    {
                        continue;
                    }
                    roster.AddToCounts(character, newHealthy, false, newWounded, element.Xp, true, -1);
                }

                roster.RemoveZeroCounts();
                LastMultiplier = (float)Math.Round(finalMultiplier, 2);
            }
            catch
            {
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
                if (CurrentParty == null || !CurrentParty.IsBandit)
                {
                    return (float)Math.Round(mult, 2);
                }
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
                    else if (settings.EnableDirectAdjust)
                    {
                        mult = Math.Max(0.1f, settings.FixedMultiplier);
                    }
                    else
                    {
                        mult = 1f;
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
