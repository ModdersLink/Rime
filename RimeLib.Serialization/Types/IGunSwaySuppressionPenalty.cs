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
	/// GunSwaySuppressionPenalty, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGunSwaySuppressionPenalty
	{
		/// <remarks>
		/// AbsolutePenalties: 'GunSwaySuppressionSettingsAbsolute' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { DistributionExponentOffset: 0.0, Standing: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } } in Casablanca, { Standing: { JumpingSprinting: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Crouching: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Prone: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 } in Glacier, { Standing: { JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 } in Kingston.<br/>
		/// </remarks>
		IGunSwaySuppressionSettingsAbsolute AbsolutePenalties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelativePenalties: 'GunSwaySuppressionSettingsRelative' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0, HorizontalRecoilMultiplierPenalty: 0.0 } in Casablanca, { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, RecoilDirectionVariationPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } in Glacier, { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } in Kingston.<br/>
		/// </remarks>
		IGunSwaySuppressionSettingsRelative RelativePenalties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
