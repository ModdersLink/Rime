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
	/// SoldierAimingConstraintEntityCommonData, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska.<br/>
	/// </remarks>
	public interface ISoldierAimingConstraintEntityCommonData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// AimingConstraintsBinding: 'AimingConstraintEntityBinding' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// Default: { ProneAimLimit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ProneAimDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska.<br/>
		/// </remarks>
		IAimingConstraintEntityBinding AimingConstraintsBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingConstraints: 'AimingConstraintsData' in Tunguska.<br/>
		/// Flags: Blittable in Tunguska.<br/>
		/// Default: { MinYaw: -180.0, MaxYaw: 180.0, MinPitch: -45.0, MaxPitch: 45.0 } in Tunguska.<br/>
		/// </remarks>
		IAimingConstraintsData AimingConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableAimingConstraintsDelay: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0.2 in Tunguska.<br/>
		/// </remarks>
		float DisableAimingConstraintsDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstraintMoveSpeedMultiplier: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 2.0 in Tunguska.<br/>
		/// </remarks>
		float ConstraintMoveSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShuffleAnimationThreshold: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0.9 in Tunguska.<br/>
		/// </remarks>
		float ShuffleAnimationThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShuffleAnimationDelay: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0.4 in Tunguska.<br/>
		/// </remarks>
		float ShuffleAnimationDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
