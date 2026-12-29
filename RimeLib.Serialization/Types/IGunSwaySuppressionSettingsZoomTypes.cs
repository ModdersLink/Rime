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
	/// GunSwaySuppressionSettingsZoomTypes, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGunSwaySuppressionSettingsZoomTypes
	{
		/// <remarks>
		/// Unzoomed: 'GunSwaySuppressionPenalty' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { AbsolutePenalties: { DistributionExponentOffset: 0.0, Standing: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } }, RelativePenalties: { IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0, HorizontalRecoilMultiplierPenalty: 0.0 } } in Casablanca, { AbsolutePenalties: { Standing: { JumpingSprinting: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Crouching: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Prone: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, RecoilDirectionVariationPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } } in Glacier, { AbsolutePenalties: { Standing: { JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } } in Kingston.<br/>
		/// </remarks>
		IGunSwaySuppressionPenalty Unzoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Zoomed: 'GunSwaySuppressionPenalty' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { AbsolutePenalties: { DistributionExponentOffset: 0.0, Standing: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } }, RelativePenalties: { IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0, HorizontalRecoilMultiplierPenalty: 0.0 } } in Casablanca, { AbsolutePenalties: { Standing: { JumpingSprinting: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Crouching: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Prone: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, RecoilDirectionVariationPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } } in Glacier, { AbsolutePenalties: { Standing: { JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } } in Kingston.<br/>
		/// </remarks>
		IGunSwaySuppressionPenalty Zoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnzoomedWithThreshold: 'GunSwaySuppressionPenalty' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { AbsolutePenalties: { DistributionExponentOffset: 0.0, Standing: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } }, RelativePenalties: { IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0, HorizontalRecoilMultiplierPenalty: 0.0 } } in Casablanca, { AbsolutePenalties: { Standing: { JumpingSprinting: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Crouching: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Prone: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, RecoilDirectionVariationPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } } in Glacier, { AbsolutePenalties: { Standing: { JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } } in Kingston.<br/>
		/// </remarks>
		IGunSwaySuppressionPenalty UnzoomedWithThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomedWithThreshold: 'GunSwaySuppressionPenalty' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { AbsolutePenalties: { DistributionExponentOffset: 0.0, Standing: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } } }, RelativePenalties: { IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0, HorizontalRecoilMultiplierPenalty: 0.0 } } in Casablanca, { AbsolutePenalties: { Standing: { JumpingSprinting: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Crouching: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, Prone: { Moving: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 }, Stationary: { MaxAnglePenalty: 0.0, MinAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, RecoilDirectionVariationPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } } in Glacier, { AbsolutePenalties: { Standing: { JumpingSprinting: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Prone: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, Crouching: { Stationary: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 }, Moving: { MinAnglePenalty: 0.0, MaxAnglePenalty: 0.0 } }, DistributionExponentOffset: 0.0 }, RelativePenalties: { HorizontalRecoilMultiplierPenalty: 0.0, IncreasePerShotPenalty: 0.0, VerticalRecoilPenalty: 0.0, FirstShotMultiplierVerticalRecoilPenalty: 0.0 } } in Kingston.<br/>
		/// </remarks>
		IGunSwaySuppressionPenalty ZoomedWithThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressionThresholdLevel: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float SuppressionThresholdLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
