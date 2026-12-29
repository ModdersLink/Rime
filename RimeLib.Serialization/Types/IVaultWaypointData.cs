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
	/// VaultWaypointData, declared in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IVaultWaypointData :
		IAbstractLocoWaypointData
	{
		/// <remarks>
		/// VaultTask: 'AILocoVaultTaskData' in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Havana, PVZGW1, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { StartPoint: { x: 0.0, y: 0.0, z: 0.0 }, ConnectTransform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, DistanceBeforeVault: 2.0, HeightBeforeVault: 1.1, LengthOfVaultableObject: 1.3, HeightAfterVault: 1.1, DistanceAfterVault: 2.0, WorldAngle: 0.0, VaultType: 0, UseClientPosition: false } in Casablanca, { StartPoint: { x: 0.0, y: 0.0, z: 0.0 }, ConnectJointTransform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, EndPointWorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, DistanceBeforeVault: 1.0, DistanceAfterVault: 2.0, HeightBeforeVault: 0.0, HeightAfterVault: 0.0, LengthOfVaultableObject: 0.5, HeightOfVaultableObject: 1.0, WorldAngle: 0.0, WaitForContinueTime: 0.0, VaultType: 0, UseConnectJointTransform: false, UseClientPosition: false } in Havana, { StartPoint: { x: 0.0, y: 0.0, z: 0.0 }, DistanceBeforeVault: 0.8, HeightBeforeVault: 0.0, LengthOfVaultableObject: 1.3, HeightAfterVault: 0.0, DistanceAfterVault: 0.0, WorldAngle: 0.0, VaultType: 0, UseClientPosition: false } in Incom, Walrus, { StartPoint: { x: 0.0, y: 0.0, z: 0.0 }, DistanceBeforeVault: 2.0, HeightBeforeVault: 1.1, HeightAfterVault: 1.1, LengthOfVaultableObject: 1.3, WorldAngle: 0.0, DistanceAfterVault: 2.0, VaultType: 0, UseClientPosition: false } in NFS12, Venice, { StartPoint: { x: 0.0, y: 0.0, z: 0.0 }, DistanceBeforeVault: 2.0, HeightBeforeVault: 1.1, LengthOfVaultableObject: 1.3, HeightAfterVault: 1.1, DistanceAfterVault: 2.0, WorldAngle: 0.0, VaultType: 0, UseClientPosition: false } in PVZGW1, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IAILocoVaultTaskData VaultTask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
