using System;
using System.Globalization;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using MCM.Common;

namespace BanditSizeControl
{
    public class MCMSettings : AttributeGlobalSettings<MCMSettings>
    {
        public override string Id => "BanditSizeControl";

        public override string DisplayName => "Bandit Size Control";

        public override string FolderName => "BanditSizeControl";

        public override string FormatType => "json";

        [SettingPropertyBool("{=bsc_direct_enable}Enable Direct Adjust", RequireRestart = false, HintText = "{=bsc_direct_enable_hint}When enabled, the fixed multiplier below is applied to bandit size. Default: off.", Order = 0, IsToggle = true)]
        [SettingPropertyGroup("{=bsc_group}Direct Adjust", GroupOrder = 1)]
        public bool EnableDirectAdjust { get; set; } = false;

        private float _fixedMultiplier = 1f;

        [SettingPropertyText("{=bsc_multiplier}Fixed Multiplier (Float)", RequireRestart = false, HintText = "{=bsc_multiplier_hint}Fixed multiplier for bandit size; e.g. 2 = double, 0.5 = half. Default 1.0.", Order = 1)]
        [SettingPropertyGroup("{=bsc_group}Direct Adjust", GroupOrder = 1)]
        public string FixedMultiplierSetting
        {
            get { return _fixedMultiplier.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _fixedMultiplier = v; }
        }

        public float FixedMultiplier => _fixedMultiplier;

        [SettingPropertyBool("{=bsc_dyn_enable}Enable Dynamic Scaling", RequireRestart = false, HintText = "{=bsc_dyn_enable_hint}Scale the multiplier with your clan renown or party size (fixed multiplier is ignored). Off disables the settings below. Default: off.", Order = 0, IsToggle = true)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public bool UseDynamicScaling { get; set; } = false;

        [SettingPropertyDropdown("{=bsc_dyn_mode}Scaling Based On", RequireRestart = false, HintText = "{=bsc_dyn_mode_hint}Which metric drives the multiplier; Off uses the fixed multiplier. Default: Clan Renown.", Order = 1)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public Dropdown<string> DynamicMode { get; set; } = new Dropdown<string>(new[] { "{=bsc_dyn_mode_none}Off", "{=bsc_dyn_mode_renown}Clan Renown", "{=bsc_dyn_mode_size}Party Size" }, 1);

        private float _renownCoefficient = 1f;

        [SettingPropertyText("{=bsc_dyn_renown_coeff}Renown Growth Coefficient (Float, % per renown)", RequireRestart = false, HintText = "{=bsc_dyn_renown_coeff_hint}Percent added to the multiplier per point of renown. Default 1%.", Order = 2)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public string RenownCoefficientSetting
        {
            get { return _renownCoefficient.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _renownCoefficient = v; }
        }

        public float RenownCoefficient => _renownCoefficient;

        private float _sizeCoefficient = 2f;

        [SettingPropertyText("{=bsc_dyn_size_coeff}Party Size Growth Coefficient (Float, % per soldier)", RequireRestart = false, HintText = "{=bsc_dyn_size_coeff_hint}Percent added to the multiplier per soldier. Default 2%.", Order = 3)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public string SizeCoefficientSetting
        {
            get { return _sizeCoefficient.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _sizeCoefficient = v; }
        }

        public float SizeCoefficient => _sizeCoefficient;

        [SettingPropertyBool("{=bsc_dyn_use_limits}Use Minimum/Maximum Multiplier", RequireRestart = false, HintText = "{=bsc_dyn_use_limits_hint}Clamp the multiplier to the minimum/maximum below. Default: off.", Order = 4)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public bool UseMultiplierLimits { get; set; } = false;

        private float _dynamicMinMultiplier = 1f;

        [SettingPropertyText("{=bsc_dyn_min}Minimum Multiplier (Float)", RequireRestart = false, HintText = "{=bsc_dyn_min_hint}Lower clamp (only while the toggle above is on). Default 1.0.", Order = 5)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public string DynamicMinMultiplierSetting
        {
            get { return _dynamicMinMultiplier.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _dynamicMinMultiplier = v; }
        }

        public float DynamicMinMultiplier => _dynamicMinMultiplier;

        private float _dynamicMaxMultiplier = 10f;

        [SettingPropertyText("{=bsc_dyn_max}Maximum Multiplier (Float)", RequireRestart = false, HintText = "{=bsc_dyn_max_hint}Upper clamp (only while the toggle above is on). Default 10.0.", Order = 6)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public string DynamicMaxMultiplierSetting
        {
            get { return _dynamicMaxMultiplier.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _dynamicMaxMultiplier = v; }
        }

        public float DynamicMaxMultiplier => _dynamicMaxMultiplier;

        [SettingPropertyBool("{=bsc_conv_enable}Enable Conversation Adjust", RequireRestart = false, HintText = "{=bsc_conv_enable_hint}Add an option in the encounter dialog to manually scale the current party's size. Default: on.", Order = 0, IsToggle = true)]
        [SettingPropertyGroup("{=bsc_group_conv}Conversation Adjust", GroupOrder = 3)]
        public bool EnableConversationAdjust { get; set; } = true;

        [SettingPropertyBool("{=bsc_allow_all}Allow Adjust All Parties (Not Recommended)", RequireRestart = false, HintText = "{=bsc_allow_all_hint}When enabled, the size adjust option appears for every party encounter (lords, caravans, etc.) instead of only bandits. Default: off.", Order = 1)]
        [SettingPropertyGroup("{=bsc_group_conv}Conversation Adjust", GroupOrder = 3)]
        public bool AllowAdjustAllParties { get; set; } = false;

        private int _maxPartySizeLimit = 0;

        [SettingPropertyText("{=bsc_max_size}Max Bandit Party Size (Integer)", RequireRestart = false, HintText = "{=bsc_max_size_hint}Cap the final bandit party size (after the multiplier); the multiplier is reduced so it never exceeds this. 0 = unlimited. Default 0.", Order = 0)]
        [SettingPropertyGroup("{=bsc_group_general}General", GroupOrder = 4)]
        public string MaxPartySizeLimitSetting
        {
            get { return _maxPartySizeLimit.ToString(CultureInfo.InvariantCulture); }
            set { if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v)) _maxPartySizeLimit = v; }
        }

        public int MaxPartySizeLimit => _maxPartySizeLimit;

        [SettingPropertyBool("{=bsc_debug}Debug Output", RequireRestart = false, HintText = "{=bsc_debug_hint}Show spawned bandit size and multiplier in the info feed. Default: off.", Order = 1)]
        [SettingPropertyGroup("{=bsc_group_general}General", GroupOrder = 4)]
        public bool DebugOutput { get; set; } = false;
    }
}
