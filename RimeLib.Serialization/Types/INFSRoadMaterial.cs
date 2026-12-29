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
	/// NFSRoadMaterial, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSRoadMaterial :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <summary>
		/// The type of NFSRoadMaterial.PhysicsMaterialPair, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMaterialDecl: 'MaterialDecl' from Genesis, Jupiter.<br/>
		/// IMaterialContainerPair?: 'MaterialContainerPair' from NFS12.<br/>
		/// </remarks>
		public union PhysicsMaterialPairUnion(IMaterialDecl, IMaterialContainerPair?);

		/// <remarks>
		/// Shader: 'SurfaceShaderInstanceDataStruct' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// Default: { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null } in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		ISurfaceShaderInstanceDataStruct Shader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsMaterialPair: 'MaterialDecl' in Genesis, Jupiter, 'MaterialContainerPair' in NFS12.<br/>
		/// Flags: Blittable in Genesis, Jupiter, none in NFS12.<br/>
		/// Default: { Packed: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		PhysicsMaterialPairUnion PhysicsMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radiosity: 'RadiosityMaterial' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IRadiosityMaterial? Radiosity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
