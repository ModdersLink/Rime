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
	/// AntPhysicsProxyBindingAsset, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IAntPhysicsProxyBindingAsset :
		IAsset
	{
		/// <remarks>
		/// AntGameState: 'AntPhysicsProxyBinding' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { IsGroundFound: { AssetId: -1 }, GroundPos: { AssetId: -1 }, GroundNormal: { AssetId: -1 } } in NFS12.<br/>
		/// </remarks>
		IAntPhysicsProxyBinding AntGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
