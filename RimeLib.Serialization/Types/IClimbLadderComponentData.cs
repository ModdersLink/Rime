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
	/// ClimbLadderComponentData, declared in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IClimbLadderComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// ClimbPhase: 'Int32' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 30 in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int ClimbPhase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectPhase: 'Int32' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1200 in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int ConnectPhase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectJointDisplacement: 'Float32' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 52.8 in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ConnectJointDisplacement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookAimingConstraints: 'AimingConstraintsData' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Tunguska, Warsaw.<br/>
		/// Default: { MinYaw: -180.0, MaxYaw: 180.0, MinPitch: -45.0, MaxPitch: 45.0 } in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IAimingConstraintsData FreeLookAimingConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'ClimbLadderBinding' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, none in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: { ClimbLadderPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ClimbLadderConnectPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ClimbLadderTransitionPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OnLadder: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LadderTopTransition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Tunguska, { ClimbLadderPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ClimbLadderConnectPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ClimbLadderTransitionPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OnLadder: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LadderTopTransition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FallHigh: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LadderVariation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, { ClimbLadderPhase: { AssetId: -1 }, ClimbLadderConnectPhase: { AssetId: -1 }, ClimbLadderTransitionPhase: { AssetId: -1 }, OnLadder: { AssetId: -1 }, LadderTopTransition: { AssetId: -1 }, FallHigh: { AssetId: -1 } } in Venice, { ClimbLadderPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ClimbLadderConnectPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ClimbLadderTransitionPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OnLadder: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LadderTopTransition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FallHigh: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Warsaw.<br/>
		/// </remarks>
		IClimbLadderBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLook: 'Boolean' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool FreeLook
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
