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
	/// EnlightenPipelineTerrainMesh, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in NFS12, Venice.<br/>
	/// </remarks>
	public interface IEnlightenPipelineTerrainMesh
	{
		/// <remarks>
		/// UvTranslation: 'Vec2' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { x: 0.0, y: 0.0 } in NFS12, Venice.<br/>
		/// </remarks>
		IVec2 UvTranslation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoundingBox: 'AxisAlignedBox' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { min: { x: 0.0, y: 0.0, z: 0.0 }, max: { x: 0.0, y: 0.0, z: 0.0 } } in NFS12, Venice.<br/>
		/// </remarks>
		IAxisAlignedBox BoundingBox
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UvTransform: 'Vec4' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in NFS12, Venice.<br/>
		/// </remarks>
		IVec4 UvTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightMapResolution: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint LightMapResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainMeshName: 'CString' in NFS12, Venice.<br/>
		/// Flags: LayoutImmutable in NFS12, Venice.<br/>
		/// Default: "" in NFS12, Venice.<br/>
		/// </remarks>
		string TerrainMeshName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
