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

        private int _banditSizeMultiplier = 1;

        [SettingPropertyText("{=bsc_multiplier}Base Bandit Size Multiplier (Integer)", RequireRestart = false, HintText = "{=bsc_multiplier_hint}Only used when Dynamic Scaling is off. Suggested 1-10 (1 = vanilla size).", Order = 0)]
        [SettingPropertyGroup("{=bsc_group}Bandit Size", GroupOrder = 1)]
        public string BanditSizeMultiplierSetting
        {
            get { return _banditSizeMultiplier.ToString(); }
            set { if (int.TryParse(value, out int v)) _banditSizeMultiplier = v; }
        }

        public int BanditSizeMultiplier => _banditSizeMultiplier;

        [SettingPropertyBool("{=bsc_dyn_enable}Enable Dynamic Scaling", RequireRestart = false, HintText = "{=bsc_dyn_enable_hint}Scale the multiplier with your clan renown or party size (base multiplier is ignored). Off disables the settings below.", Order = 0, IsToggle = true)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public bool UseDynamicScaling { get; set; } = false;

        [SettingPropertyDropdown("{=bsc_dyn_mode}Scaling Based On", RequireRestart = false, HintText = "{=bsc_dyn_mode_hint}Which metric drives the multiplier; Off uses the base multiplier.", Order = 1)]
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

        [SettingPropertyBool("{=bsc_dyn_use_limits}Use Minimum/Maximum Multiplier", RequireRestart = false, HintText = "{=bsc_dyn_use_limits_hint}Clamp the multiplier to the minimum/maximum below.", Order = 4)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public bool UseMultiplierLimits { get; set; } = false;

        private float _dynamicMinMultiplier = 1f;

        [SettingPropertyText("{=bsc_dyn_min}Minimum Multiplier (Float)", RequireRestart = false, HintText = "{=bsc_dyn_min_hint}Lower clamp (only while the toggle above is on).", Order = 5)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public string DynamicMinMultiplierSetting
        {
            get { return _dynamicMinMultiplier.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _dynamicMinMultiplier = v; }
        }

        public float DynamicMinMultiplier => _dynamicMinMultiplier;

        private float _dynamicMaxMultiplier = 10f;

        [SettingPropertyText("{=bsc_dyn_max}Maximum Multiplier (Float)", RequireRestart = false, HintText = "{=bsc_dyn_max_hint}Upper clamp (only while the toggle above is on).", Order = 6)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public string DynamicMaxMultiplierSetting
        {
            get { return _dynamicMaxMultiplier.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _dynamicMaxMultiplier = v; }
        }

        public float DynamicMaxMultiplier => _dynamicMaxMultiplier;

        private float _maxPartySizeLimit = 1000f;

        [SettingPropertyText("{=bsc_max_size}Max Bandit Party Size (Float)", RequireRestart = false, HintText = "{=bsc_max_size_hint}Cap the final bandit party size (after the multiplier); the multiplier is reduced so it never exceeds this. 0 = unlimited.", Order = 0)]
        [SettingPropertyGroup("{=bsc_group_general}General", GroupOrder = 3)]
        public string MaxPartySizeLimitSetting
        {
            get { return _maxPartySizeLimit.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _maxPartySizeLimit = v; }
        }

        public float MaxPartySizeLimit => _maxPartySizeLimit;

        [SettingPropertyBool("{=bsc_debug}Debug Output", RequireRestart = false, HintText = "{=bsc_debug_hint}Show spawned bandit size and multiplier in the info feed.", Order = 1)]
        [SettingPropertyGroup("{=bsc_group_general}General", GroupOrder = 3)]
        public bool DebugOutput { get; set; } = false;
    }
}
