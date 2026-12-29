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
	/// PSDWrapAsset, declared in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IPSDWrapAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Resource: 'ResourceRef' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Talladega, none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ResourceRef Resource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceMesh: 'PSDMeshSubsetIdentifier' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Default: { LOD: 0 } in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Talladega, { Lod: 0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IPSDMeshSubsetIdentifier SourceMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetMesh: 'PSDMeshSubsetIdentifier' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Default: { LOD: 0 } in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Talladega, { Lod: 0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IPSDMeshSubsetIdentifier TargetMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
