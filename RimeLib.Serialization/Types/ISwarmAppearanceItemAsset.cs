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
	/// SwarmAppearanceItemAsset, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ISwarmAppearanceItemAsset :
		ISimpleAppearanceItemData
	{
		/// <remarks>
		/// PropOffsetRotation: 'Vec3' in Excalibur, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur, Morrison.<br/>
		/// </remarks>
		IVec3 PropOffsetRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropOffsetTranslation: 'Vec3' in Excalibur, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur, Morrison.<br/>
		/// </remarks>
		IVec3 PropOffsetTranslation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TintableTextureArray: 'SwarmStaticTintableTexturesInfo' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Default: { ShaderParameterName: "diffuseArray", TintableTextures: null } in Excalibur, { TintableTextures: null, ShaderParameterName: "diffuseArray" } in Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		ISwarmStaticTintableTexturesInfo TintableTextureArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RealCharacterItem: 'SimpleAppearanceItemData[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<ISimpleAppearanceItemData?> RealCharacterItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TexturesWrapperAssetName: 'CString' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in Excalibur, Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		string TexturesWrapperAssetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachedBlueprint: 'ObjectBlueprint[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IObjectBlueprint?> AttachedBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshBlueprintName: 'CString[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<string> MeshBlueprintName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TexturesWrapper: 'SwarmTintableTextureArrayAsset' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		ISwarmTintableTextureArrayAsset? TexturesWrapper
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicTextureArrays: 'SwarmTextureArrayInfo[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<ISwarmTextureArrayInfo?> DynamicTextureArrays
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartType: 'CrowdPartType' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 780854466 in Excalibur, Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		CrowdPartType PartType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropOffsetScale: 'Float32' in Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Morrison.<br/>
		/// Default: 1.0 in Excalibur, Morrison.<br/>
		/// </remarks>
		float PropOffsetScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropTargetBoneIndex: 'Int32' in Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Morrison.<br/>
		/// Default: 0 in Excalibur, Morrison.<br/>
		/// </remarks>
		int PropTargetBoneIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinShadowLod: 'UInt8' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Glacier, Morrison.<br/>
		/// </remarks>
		byte MinShadowLod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyScaleAndJitter: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Excalibur, Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		bool ApplyScaleAndJitter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderInLrv: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Excalibur, Glacier, Morrison.<br/>
		/// </remarks>
		bool RenderInLrv
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPropItem: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, Glacier, Morrison.<br/>
		/// </remarks>
		bool IsPropItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropDataArray: 'CrowdPropDataRaw[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ICrowdPropDataRaw> PropDataArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectiveScreenSpaceContactShadowEnable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		bool SelectiveScreenSpaceContactShadowEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviewAsset: 'SwarmAppearanceItemPreviewAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ISwarmAppearanceItemPreviewAsset? PreviewAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastLODIsBillboard: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		bool LastLODIsBillboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomizedShaderParams: 'RandomizedShaderParameter[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IRandomizedShaderParameter?> RandomizedShaderParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
