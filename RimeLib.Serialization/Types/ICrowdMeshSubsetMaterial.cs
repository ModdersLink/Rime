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
	/// CrowdMeshSubsetMaterial, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Talladega, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface ICrowdMeshSubsetMaterial
	{
		/// <remarks>
		/// VertexMaterial: 'CrowdVertexMaterial' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Talladega, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { VertexFormat: 0, SkinningType: 0 } in Excalibur, Pamplona, { SkinningType: 0, VertexFormat: 0 } in Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		ICrowdVertexMaterial VertexMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceMaterial: 'CrowdSurfaceMaterial' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Talladega, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { MaterialIndex: 0 } in Excalibur, Glacier, Morrison, Pamplona, Roboto.<br/>
		/// </remarks>
		ICrowdSurfaceMaterial SurfaceMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
