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
	/// StreamedDerelictSpawnLocationEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IStreamedDerelictSpawnLocationEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// OBBTransform: 'LinearTransform' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Roboto.<br/>
		/// </remarks>
		ILinearTransform OBBTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HalfExtents: 'Vec3' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { x: 0.5, y: 0.5, z: 0.5 } in Roboto.<br/>
		/// </remarks>
		IVec3 HalfExtents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DerelictSpawnLocationKey: 'DerelictSpawnLocationKey' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IDerelictSpawnLocationKey? DerelictSpawnLocationKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
