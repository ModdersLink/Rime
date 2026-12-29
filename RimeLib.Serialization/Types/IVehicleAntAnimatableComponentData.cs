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
	/// VehicleAntAnimatableComponentData, declared in NFS12, PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IVehicleAntAnimatableComponentData :
		IAntAnimatableComponentData,
		ILodAntAnimatableComponentData,
		IGameComponentData
	{
		/// <remarks>
		/// Bindings: 'VehicleAntAnimatableBindings' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IVehicleAntAnimatableBindings? Bindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerBasedActivation: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool ControllerBasedActivation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleBinding: 'VehicleAntLodBinding' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// Default: { TargetingEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitReactionsEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1.<br/>
		/// </remarks>
		IVehicleAntLodBinding VehicleBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementBinding: 'VehicleAntMovementBinding' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// Default: { MovementSpeedX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MovementSpeedY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VelocityUpDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimUpDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IVehicleAntMovementBinding MovementBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
