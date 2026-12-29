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
	/// DynamicMorphData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IDynamicMorphData :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of DynamicMorphData.BufferParameterHandle, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Contact.<br/>
		/// IParamDbKeySerialized: 'ParamDbKeySerialized' from Morrison.<br/>
		/// </remarks>
		public union BufferParameterHandleUnion(uint, IParamDbKeySerialized);

		/// <remarks>
		/// Mesh: 'MeshBaseAsset' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IMeshBaseAsset? Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComponentGeometry: 'GeometryModifier' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IGeometryModifier? ComponentGeometry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComponentTextures: 'TextureModifier[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<ITextureModifier?> ComponentTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeLayout: 'DynamicMorphShapeLayout' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IDynamicMorphShapeLayout? ShapeLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VectorParameters: 'ShaderParameterVector[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<IShaderParameterVector> VectorParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureParameters: 'ShaderParameterTexture[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<IShaderParameterTexture> TextureParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacePoserEnableSignal: 'AntRef' in Contact, Morrison.<br/>
		/// Flags: Blittable in Contact, none in Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef FacePoserEnableSignal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacePoserLayoutName: 'CString' in Contact, Morrison.<br/>
		/// Flags: LayoutImmutable in Contact, Morrison.<br/>
		/// Default: "" in Contact, Morrison.<br/>
		/// </remarks>
		string FacePoserLayoutName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacePoserSlotPrefix: 'CString' in Contact, Morrison.<br/>
		/// Flags: LayoutImmutable in Contact, Morrison.<br/>
		/// Default: "Face" in Contact, Morrison.<br/>
		/// </remarks>
		string FacePoserSlotPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccessoryMeshes: 'DynamicWrappedMeshAsset[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<IDynamicWrappedMeshAsset?> AccessoryMeshes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BufferParameterHandle: 'UInt32' in Contact, 'ParamDbKeySerialized' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Blittable in Morrison.<br/>
		/// Default: 0 in Contact, { Data: "00000000-0000-0000-0000-000000000000" } in Morrison.<br/>
		/// </remarks>
		BufferParameterHandleUnion BufferParameterHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TraceLayerHashes: 'UInt64[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ulong> TraceLayerHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendShapeGeometry: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: true in Contact, Morrison.<br/>
		/// </remarks>
		bool BlendShapeGeometry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeOverrides: 'DynamicMorphShapeOverride[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IDynamicMorphShapeOverride> ShapeOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshWrapRemappingResource: 'ResourceRef' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// </remarks>
		ResourceRef MeshWrapRemappingResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeSkeleton: 'SkeletonAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ISkeletonAsset? RuntimeSkeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoundsBone: 'GameplayBones' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1 in Morrison.<br/>
		/// </remarks>
		GameplayBones BoundsBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoundsRadius: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float BoundsRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshComputeEnabled: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool MeshComputeEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshWrapEnabled: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool MeshWrapEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
