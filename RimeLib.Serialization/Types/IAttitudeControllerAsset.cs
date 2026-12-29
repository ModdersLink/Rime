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
	/// AttitudeControllerAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAttitudeControllerAsset :
		IControllerAsset
	{
		/// <remarks>
		/// Target: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttitudeData: 'AttitudeData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { HeadPitchOffset: 0.0, HeadYawOffset: 0.0, HeadRollOffset: 0.0, HeadPitchOnYaw: 0.0, HeadRollOnYaw: 0.0, SpinePitchOffset: 0.0, SpineYawOffset: 0.0, SpineRollOffset: 0.0, SpinePitchOnYaw: 0.0, SpineRollOnYaw: 0.0, HeadLag: 0.0, SpineLag: 0.0, HeadPull: 0.5, HeadReach: 0.5, SpinePull: 0.25, SpineReach: 0.25, HeadPitchMaxLimit: 40.0, HeadPitchMinLimit: -40.0, HeadYawMaxLimit: 80.0, HeadYawMinLimit: -80.0, HeadRollMaxLimit: 30.0, HeadRollMinLimit: -30.0, HeadPitchOnYawMaxLimit: 30.0, HeadPitchOnYawMinLimit: -30.0, HeadRollOnYawMaxLimit: 30.0, HeadRollOnYawMinLimit: -30.0, SpinePitchMaxLimit: 5.0, SpinePitchMinLimit: -5.0, SpineYawMaxLimit: 5.0, SpineYawMinLimit: -5.0, SpineRollMaxLimit: 5.0, SpineRollMinLimit: -5.0, SpinePitchOnYawMaxLimit: 30.0, SpinePitchOnYawMinLimit: -30.0, SpineRollOnYawMaxLimit: 30.0, SpineRollOnYawMinLimit: -30.0, HeadYawAngularVelocity: 150.0, HeadYawAcceleration: 1000.0, HeadYawDeceleration: 500.0, HeadPitchAngularVelocity: 150.0, HeadPitchAcceleration: 1000.0, HeadPitchDeceleration: 500.0, SpineAngularVelocity: 150.0, SpineAcceleration: 1000.0, SpineDeceleration: 500.0, DNNHeadVelocity: 25.0, DNNHeadWeight: 0.0, DNNHeadYawMax: 120.0, DNNHeadPitchForwardMax: 60.0, DNNHeadPitchSideMax: 40.0, DNNHeadPitchForwardMin: 75.0, DNNHeadPitchSideMin: 40.0, DNNHeadDirectBehindYawZone: 135.0, DNNHeadDirectBehindPitchZone: 140.0, DNNHeadDirectAbovePitchZone: 60.0, EnableHeadStabilizer: true, HeadStabilizerPitchDampening: 0.5, EnableHeadRollOnYaw: false } in FC25, { HeadPitchOffset: 0.0, HeadYawOffset: 0.0, HeadRollOffset: 0.0, HeadPitchOnYaw: 0.0, HeadRollOnYaw: 0.0, SpinePitchOffset: 0.0, SpineYawOffset: 0.0, SpineRollOffset: 0.0, SpinePitchOnYaw: 0.0, SpineRollOnYaw: 0.0, HeadLag: 0.0, SpineLag: 0.0, HeadPull: 0.5, HeadReach: 0.5, SpinePull: 0.25, SpineReach: 0.25, HeadPitchMaxLimit: 40.0, HeadPitchMinLimit: -40.0, HeadYawMaxLimit: 80.0, HeadYawMinLimit: -80.0, HeadRollMaxLimit: 30.0, HeadRollMinLimit: -30.0, HeadPitchOnYawMaxLimit: 30.0, HeadPitchOnYawMinLimit: -30.0, HeadRollOnYawMaxLimit: 30.0, HeadRollOnYawMinLimit: -30.0, SpinePitchMaxLimit: 5.0, SpinePitchMinLimit: -5.0, SpineYawMaxLimit: 5.0, SpineYawMinLimit: -5.0, SpineRollMaxLimit: 5.0, SpineRollMinLimit: -5.0, SpinePitchOnYawMaxLimit: 30.0, SpinePitchOnYawMinLimit: -30.0, SpineRollOnYawMaxLimit: 30.0, SpineRollOnYawMinLimit: -30.0, HeadYawAngularVelocity: 150.0, HeadYawAcceleration: 1000.0, HeadYawDeceleration: 500.0, HeadPitchAngularVelocity: 150.0, HeadPitchAcceleration: 1000.0, HeadPitchDeceleration: 500.0, SpineAngularVelocity: 150.0, SpineAcceleration: 1000.0, SpineDeceleration: 500.0, DNNHeadVelocity: 25.0, DNNHeadWeight: 0.0, DNNHeadYawMax: 120.0, DNNHeadPitchForwardMax: 60.0, DNNHeadPitchSideMax: 40.0, DNNHeadPitchForwardMin: 75.0, DNNHeadPitchSideMin: 40.0, DNNHeadDirectBehindYawZone: 135.0, DNNHeadDirectBehindPitchZone: 140.0, DNNHeadDirectAbovePitchZone: 60.0, EnableHeadStabilizer: 1.0, HeadStabilizerPitchDampening: 0.5, EnableHeadRollOnYaw: 0.0 } in FC26.<br/>
		/// </remarks>
		IAttitudeData AttitudeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadStablizationCorrection: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool HeadStablizationCorrection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
