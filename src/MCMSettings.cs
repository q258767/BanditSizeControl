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

        [SettingPropertyText("{=bsc_multiplier}Base Bandit Size Multiplier (Integer)", RequireRestart = false, HintText = "{=bsc_multiplier_hint}Integer. ONLY used when Dynamic Scaling is OFF - while Dynamic Scaling is enabled this value is ignored (the two modes never apply at the same time). Suggested range 1-10. 1 = vanilla size.", Order = 0)]
        [SettingPropertyGroup("{=bsc_group}Bandit Size", GroupOrder = 1)]
        public string BanditSizeMultiplierSetting
        {
            get { return _banditSizeMultiplier.ToString(); }
            set { if (int.TryParse(value, out int v)) _banditSizeMultiplier = v; }
        }

        public int BanditSizeMultiplier => _banditSizeMultiplier;

        [SettingPropertyBool("{=bsc_dyn_enable}Enable Dynamic Scaling", RequireRestart = false, HintText = "{=bsc_dyn_enable_hint}When enabled, dynamic scaling takes priority and the base multiplier above is completely ignored (the two modes are mutually exclusive). The multiplier is 1 + (renown or party size) x (coefficient %). Disabling this toggle disables the settings below.", Order = 0, IsToggle = true)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public bool UseDynamicScaling { get; set; } = false;

        [SettingPropertyDropdown("{=bsc_dyn_mode}Scaling Based On", RequireRestart = false, HintText = "{=bsc_dyn_mode_hint}Which metric drives the multiplier. Off uses the base multiplier.", Order = 1)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public Dropdown<string> DynamicMode { get; set; } = new Dropdown<string>(new[] { "{=bsc_dyn_mode_none}Off", "{=bsc_dyn_mode_renown}Clan Renown", "{=bsc_dyn_mode_size}Party Size" }, 1);

        private float _renownCoefficient = 1f;

        [SettingPropertyText("{=bsc_dyn_renown_coeff}Renown Growth Coefficient (Float, % per renown)", RequireRestart = false, HintText = "{=bsc_dyn_renown_coeff_hint}Float, use a decimal point (e.g. 1.5). Each point of renown adds this percent to the multiplier. Default 1 (1%), i.e. 100 renown adds +100% (2x).", Order = 2)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public string RenownCoefficientSetting
        {
            get { return _renownCoefficient.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _renownCoefficient = v; }
        }

        public float RenownCoefficient => _renownCoefficient;

        private float _sizeCoefficient = 2f;

        [SettingPropertyText("{=bsc_dyn_size_coeff}Party Size Growth Coefficient (Float, % per soldier)", RequireRestart = false, HintText = "{=bsc_dyn_size_coeff_hint}Float, use a decimal point (e.g. 0.5). Each soldier adds this percent to the multiplier. Default 2 (2%), i.e. 100 soldiers adds +200% (3x).", Order = 3)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public string SizeCoefficientSetting
        {
            get { return _sizeCoefficient.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _sizeCoefficient = v; }
        }

        public float SizeCoefficient => _sizeCoefficient;

        [SettingPropertyBool("{=bsc_dyn_use_limits}Use Minimum/Maximum Multiplier", RequireRestart = false, HintText = "{=bsc_dyn_use_limits_hint}Clamp the effective multiplier to the minimum/maximum values below.", Order = 4)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public bool UseMultiplierLimits { get; set; } = false;

        private float _dynamicMinMultiplier = 1f;

        [SettingPropertyText("{=bsc_dyn_min}Minimum Multiplier (Float)", RequireRestart = false, HintText = "{=bsc_dyn_min_hint}Float. The effective multiplier never goes below this value (only while the clamp toggle above is on).", Order = 5)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public string DynamicMinMultiplierSetting
        {
            get { return _dynamicMinMultiplier.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _dynamicMinMultiplier = v; }
        }

        public float DynamicMinMultiplier => _dynamicMinMultiplier;

        private float _dynamicMaxMultiplier = 10f;

        [SettingPropertyText("{=bsc_dyn_max}Maximum Multiplier (Float)", RequireRestart = false, HintText = "{=bsc_dyn_max_hint}Float. The effective multiplier never exceeds this value (only while the clamp toggle above is on).", Order = 6)]
        [SettingPropertyGroup("{=bsc_group_dynamic}Dynamic Scaling", GroupOrder = 2)]
        public string DynamicMaxMultiplierSetting
        {
            get { return _dynamicMaxMultiplier.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _dynamicMaxMultiplier = v; }
        }

        public float DynamicMaxMultiplier => _dynamicMaxMultiplier;

        private float _maxPartySizeLimit = 1000f;

        [SettingPropertyText("{=bsc_max_size}Max Bandit Party Size (Float)", RequireRestart = false, HintText = "{=bsc_max_size_hint}Float. The FINAL bandit party size (number of soldiers, after the multiplier is applied) is capped at this value in BOTH base and dynamic mode. 0 = unlimited. Default 1000.", Order = 0)]
        [SettingPropertyGroup("{=bsc_group_general}General", GroupOrder = 3)]
        public string MaxPartySizeLimitSetting
        {
            get { return _maxPartySizeLimit.ToString("0.##", CultureInfo.InvariantCulture); }
            set { if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) _maxPartySizeLimit = v; }
        }

        public float MaxPartySizeLimit => _maxPartySizeLimit;

        [SettingPropertyBool("{=bsc_debug}Debug Output", RequireRestart = false, HintText = "{=bsc_debug_hint}When enabled, each time a new bandit party spawns, print its name, actual size and applied multiplier in the bottom-left info feed to verify the multiplier works.", Order = 1)]
        [SettingPropertyGroup("{=bsc_group_general}General", GroupOrder = 3)]
        public bool DebugOutput { get; set; } = false;
    }
}
