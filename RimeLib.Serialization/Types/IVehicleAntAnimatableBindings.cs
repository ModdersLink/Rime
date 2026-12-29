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
	/// VehicleAntAnimatableBindings, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IVehicleAntAnimatableBindings :
		IAsset
	{
		/// <remarks>
		/// RigidBodyBoneName: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "ANT_BODY_ROCK" in NFS12.<br/>
		/// </remarks>
		string RigidBodyBoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputBoneName: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "USER_INPUT" in NFS12.<br/>
		/// </remarks>
		string InputBoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateBinding: 'VehicleGameStateBinding' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DoTeleport: { AssetId: -1 }, DoGroundAttachment: { AssetId: -1 }, IsGenericAnimation: { AssetId: -1 } } in NFS12.<br/>
		/// </remarks>
		IVehicleGameStateBinding GameStateBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bindings: 'VehicleAntAnimatableBinding[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IVehicleAntAnimatableBinding?> Bindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
