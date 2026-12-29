///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// DiceAIDifficultySettingsContainer, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceAIDifficultySettingsContainer :
		IAsset
	{
		/// <summary>
		/// The type of DiceAIDifficultySettingsContainer.TargetAcquisitionTimeScale, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITweakableFloat: 'TweakableFloat' from Glacier.<br/>
		/// float: 'Float32' from Kingston.<br/>
		/// </remarks>
		public union TargetAcquisitionTimeScaleUnion(ITweakableFloat, float);

		/// <summary>
		/// The type of DiceAIDifficultySettingsContainer.AccuracyTimeToMax, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITweakableFloat: 'TweakableFloat' from Glacier.<br/>
		/// float: 'Float32' from Kingston.<br/>
		/// </remarks>
		public union AccuracyTimeToMaxUnion(ITweakableFloat, float);

		/// <summary>
		/// The type of DiceAIDifficultySettingsContainer.AccuracyRadiusMultiplier, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITweakableFloat: 'TweakableFloat' from Glacier.<br/>
		/// float: 'Float32' from Kingston.<br/>
		/// </remarks>
		public union AccuracyRadiusMultiplierUnion(ITweakableFloat, float);

		/// <remarks>
		/// SupportGadgetCooldownMultiplier: 'TweakableFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 1.0 } in Glacier.<br/>
		/// </remarks>
		ITweakableFloat SupportGadgetCooldownMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccuracyTimeToMin: 'TweakableFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 1.0 } in Glacier.<br/>
		/// </remarks>
		ITweakableFloat AccuracyTimeToMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackGadgetCooldownMultiplier: 'TweakableFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 1.0 } in Glacier.<br/>
		/// </remarks>
		ITweakableFloat AttackGadgetCooldownMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetAcquisitionTimeScale: 'TweakableFloat' in Glacier, 'Float32' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 1.0 } in Glacier, 1.0 in Kingston.<br/>
		/// </remarks>
		TargetAcquisitionTimeScaleUnion TargetAcquisitionTimeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccuracyTimeToMax: 'TweakableFloat' in Glacier, 'Float32' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 1.0 } in Glacier, 1.0 in Kingston.<br/>
		/// </remarks>
		AccuracyTimeToMaxUnion AccuracyTimeToMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccuracyRadiusMultiplier: 'TweakableFloat' in Glacier, 'Float32' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 1.0 } in Glacier, 1.0 in Kingston.<br/>
		/// </remarks>
		AccuracyRadiusMultiplierUnion AccuracyRadiusMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MasterDifficulty: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float MasterDifficulty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
