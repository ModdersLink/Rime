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
	/// AimingConstraintEntityCommonData, declared in Havana, MOHW, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, MOHW, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IAimingConstraintEntityCommonData :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// AimingConstraintsBinding: 'AimingConstraintEntityBinding' in Havana, MOHW, Venice, Warsaw.<br/>
		/// Flags: none in Havana, MOHW, Venice, Warsaw.<br/>
		/// Default: { ProneAimLimit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ProneAimDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, Warsaw, { ProneAimLimit: { AssetId: -1 }, ProneAimDistance: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		IAimingConstraintEntityBinding AimingConstraintsBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingConstraints: 'AimingConstraintsData' in Havana, MOHW, Venice, Warsaw.<br/>
		/// Flags: Blittable in Havana, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { MinYaw: -180.0, MaxYaw: 180.0, MinPitch: -45.0, MaxPitch: 45.0 } in Havana, Venice, Warsaw.<br/>
		/// </remarks>
		IAimingConstraintsData AimingConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableAimingConstraintsDelay: 'Float32' in Havana, MOHW, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Venice, Warsaw.<br/>
		/// Default: 0.2 in Havana, Venice, Warsaw.<br/>
		/// </remarks>
		float DisableAimingConstraintsDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstraintMoveSpeedMultiplier: 'Float32' in Havana, MOHW, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Venice, Warsaw.<br/>
		/// Default: 2.0 in Havana, Venice, Warsaw.<br/>
		/// </remarks>
		float ConstraintMoveSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShuffleAnimationThreshold: 'Float32' in Havana, MOHW, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Venice, Warsaw.<br/>
		/// Default: 0.9 in Havana, Venice, Warsaw.<br/>
		/// </remarks>
		float ShuffleAnimationThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShuffleAnimationDelay: 'Float32' in Havana, MOHW, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, Venice, Warsaw.<br/>
		/// Default: 0.4 in Havana, Venice, Warsaw.<br/>
		/// </remarks>
		float ShuffleAnimationDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
