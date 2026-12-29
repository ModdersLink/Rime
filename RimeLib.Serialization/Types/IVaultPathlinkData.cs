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
	/// VaultPathlinkData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IVaultPathlinkData :
		IAIPathLinkData
	{
		/// <remarks>
		/// VaultWaypointData: 'AILocoVaultTaskData' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { StartPoint: { x: 0.0, y: 0.0, z: 0.0 }, ConnectTransform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, DistanceBeforeVault: 2.0, HeightBeforeVault: 1.1, LengthOfVaultableObject: 1.3, HeightAfterVault: 1.1, DistanceAfterVault: 2.0, WorldAngle: 0.0, VaultType: 0, UseClientPosition: false } in Casablanca.<br/>
		/// </remarks>
		IAILocoVaultTaskData VaultWaypointData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
