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
	/// StreamerLoadGridData, declared in Genesis, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, NFS12.<br/>
	/// </remarks>
	public interface IStreamerLoadGridData :
		IGameComponentEntityData,
		IGameEntityData
	{
		/// <remarks>
		/// ActivationTransform: 'LinearTransform' in Genesis, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Genesis, NFS12.<br/>
		/// </remarks>
		ILinearTransform ActivationTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grid: 'StreamerGrid' in Genesis, NFS12.<br/>
		/// Flags: none in Genesis, NFS12.<br/>
		/// </remarks>
		IStreamerGrid? Grid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
