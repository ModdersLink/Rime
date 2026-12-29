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
	/// GearMeshData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IGearMeshData
	{
		/// <remarks>
		/// MeshOffset: 'LinearTransform' in Beyond, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Morrison.<br/>
		/// </remarks>
		ILinearTransform MeshOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mesh: 'MeshBaseAsset' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IMeshBaseAsset? Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
