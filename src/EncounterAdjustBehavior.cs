using System;
using System.Globalization;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace BanditSizeControl
{
    public class EncounterAdjustBehavior : CampaignBehaviorBase
    {
        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
        }

        public override void SyncData(IDataStore dataStore)
        {
        }

        private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
        {
            try
            {
                campaignGameStarter.AddGameMenuOption(
                    "encounter",
                    "bsc_adjust_bandit_size",
                    new TextObject("{=bsc_enc_adjust}Adjust this bandit party's size...").ToString(),
                    OnAdjustCondition,
                    OnAdjustConsequence,
                    isLeave: false);
            }
            catch
            {
            }
        }

        private static bool OnAdjustCondition(MenuCallbackArgs args)
        {
            try
            {
                MCMSettings settings = MCMSettings.Instance;
                if (settings == null || !settings.EnableConversationAdjust)
                {
                    return false;
                }
                if (PlayerEncounter.EncounteredMobileParty == null)
                {
                    return false;
                }
                MobileParty party = PlayerEncounter.EncounteredMobileParty;
                if (party == null || party.IsMainParty)
                {
                    return false;
                }
                if (!settings.AllowAdjustAllParties && !party.IsBandit)
                {
                    return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void OnAdjustConsequence(MenuCallbackArgs args)
        {
            try
            {
                MobileParty party = PlayerEncounter.EncounteredMobileParty;
                if (party == null || party.IsMainParty)
                {
                    return;
                }
                MCMSettings settings = MCMSettings.Instance;
                if (settings == null || !settings.EnableConversationAdjust)
                {
                    return;
                }
                if (!settings.AllowAdjustAllParties && !party.IsBandit)
                {
                    return;
                }

                TextObject title = new TextObject("{=bsc_enc_title}Adjust Party Size");
                TextObject text = new TextObject("{=bsc_enc_text}Enter a multiplier to apply to this party's size. This takes effect immediately and is applied to the current size.");
                TextObject confirmText = new TextObject("{=bsc_confirm}Confirm");
                TextObject cancelText = new TextObject("{=bsc_cancel}Cancel");

                InformationManager.ShowTextInquiry(
                    new TextInquiryData(
                        title.ToString(),
                        text.ToString(),
                        true,
                        true,
                        confirmText.ToString(),
                        cancelText.ToString(),
                        input => ApplyMultiplier(party, input),
                        null,
                        false,
                        null,
                        null,
                        "1"));
            }
            catch
            {
            }
        }

        private static void ApplyMultiplier(MobileParty party, string input)
        {
            try
            {
                float multiplier;
                if (!float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out multiplier) || multiplier <= 0f)
                {
                    multiplier = SubModule.GetBanditSizeMultiplier();
                }

                int before = party.MemberRoster != null ? party.MemberRoster.TotalManCount : 0;
                SubModule.ScalePartyRoster(party, multiplier);
                int after = party.MemberRoster != null ? party.MemberRoster.TotalManCount : 0;

                TextObject msg = new TextObject("{=bsc_enc_msg}{PARTY} size changed from {BEFORE} to {AFTER} (multiplier {MULT})");
                msg.SetTextVariable("PARTY", party.Name != null ? party.Name.ToString() : new TextObject("{=bsc_unknown_party}Unknown party").ToString());
                msg.SetTextVariable("BEFORE", before);
                msg.SetTextVariable("AFTER", after);
                msg.SetTextVariable("MULT", multiplier.ToString("0.##", CultureInfo.InvariantCulture));
                InformationManager.DisplayMessage(new InformationMessage(msg.ToString()));
            }
            catch
            {
            }
        }
    }
}
