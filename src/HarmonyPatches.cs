using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace BanditSizeControl
{
    internal static class HarmonyPatches
    {
        internal static IEnumerable<CodeInstruction> InitializeRosterTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> list = instructions.ToList();
            int inserted = 0;
            for (int i = 0; i < list.Count; i++)
            {
                CodeInstruction instr = list[i];
                if (instr.opcode == OpCodes.Call && instr.operand is MethodBase method
                    && method.Name == "RoundRandomized"
                    && method.DeclaringType == typeof(MBRandom))
                {
                    // stack: [f]
                    list.Insert(i, new CodeInstruction(OpCodes.Call, typeof(SubModule).GetMethod(nameof(SubModule.GetBanditSizeMultiplier), BindingFlags.Static | BindingFlags.Public)));
                    // stack: [f, multiplier]
                    list.Insert(i + 1, new CodeInstruction(OpCodes.Mul));
                    // stack: [f * multiplier]
                    inserted++;
                    i += 2;
                }
            }
            if (inserted == 0)
            {
                throw new Exception("BanditSizeControl: failed to locate MBRandom.RoundRandomized calls in PartySizeLimitModel.FindAppropriateInitialRosterForMobileParty. Patch skipped.");
            }
            return list;
        }

        internal static void InitializeRosterPrefix(MobileParty party, PartyTemplateObject partyTemplate)
        {
            SubModule.CurrentParty = party;
            SubModule.CapMultiplier = 0f;
            try
            {
                float limit = 0f;
                MCMSettings settings = MCMSettings.Instance;
                if (settings != null)
                {
                    limit = settings.MaxPartySizeLimit;
                }
                if (limit <= 0f || partyTemplate == null)
                {
                    return;
                }
                float maxOriginal = 0f;
                foreach (PartyTemplateStack st in partyTemplate.Stacks)
                {
                    if (st.Character == null || st.MaxValue <= 0)
                    {
                        continue;
                    }
                    maxOriginal += st.MaxValue;
                }
                if (maxOriginal > 0f)
                {
                    SubModule.CapMultiplier = limit / maxOriginal;
                }
            }
            catch
            {
            }
        }

        internal static void InitializeRosterPostfix(MobileParty party)
        {
            try
            {
                SubModule.CurrentParty = null;
                if (!IsDebugEnabled())
                {
                    return;
                }
                if (party == null || !party.IsBandit)
                {
                    return;
                }
                int after = (party.MemberRoster != null) ? party.MemberRoster.TotalManCount : 0;
                float mult = SubModule.LastMultiplier;
                int before = (mult > 0f) ? (int)Math.Round((float)after / mult) : after;
                string name = (party.Name != null) ? party.Name.ToString() : new TextObject("{=bsc_unknown_party}Unknown party").ToString();
                TextObject msg = new TextObject("{=bsc_debug_msg}{PARTY} size changed from {BEFORE} to {AFTER} (multiplier {MULT})");
                msg.SetTextVariable("PARTY", name);
                msg.SetTextVariable("BEFORE", before);
                msg.SetTextVariable("AFTER", after);
                msg.SetTextVariable("MULT", mult.ToString("0.#"));
                string text = msg.ToString();
                if (SubModule.LastDynamicDescription != null)
                {
                    text += SubModule.LastDynamicDescription;
                }
                if (SubModule.LastLimitDescription != null)
                {
                    text += SubModule.LastLimitDescription;
                }
                InformationManager.DisplayMessage(new InformationMessage(text));
            }
            catch
            {
            }
        }

        private static bool IsDebugEnabled()
        {
            try
            {
                MCMSettings settings = MCMSettings.Instance;
                return settings != null && settings.DebugOutput;
            }
            catch
            {
                return false;
            }
        }
    }
}
