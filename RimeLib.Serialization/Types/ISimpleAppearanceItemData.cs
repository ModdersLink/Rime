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
	/// SimpleAppearanceItemData, declared in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ISimpleAppearanceItemData :
		ICulledAppearanceItemData,
		ICommonAppearanceItemData
	{
		/// <summary>
		/// The type of SimpleAppearanceItemData.MaterialParameters, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IItemMeshMaterialVariation?&gt;: 'ItemMeshMaterialVariation[]' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// IList&lt;IMaterialParameters&gt;: 'MaterialParameters[]' from Pamplona.<br/>
		/// </remarks>
		public union MaterialParametersUnion(IList<IItemMeshMaterialVariation?>, IList<IMaterialParameters>);

		/// <remarks>
		/// Variation: 'ObjectVariation' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IObjectVariation? Variation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialParameters: 'ItemMeshMaterialVariation[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega, 'MaterialParameters[]' in Pamplona.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// </remarks>
		MaterialParametersUnion MaterialParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset: 'Asset' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IAsset? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationHash: 'UInt32' in Contact, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Roboto.<br/>
		/// Default: 0 in Contact, Roboto.<br/>
		/// </remarks>
		uint VariationHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalVariations: 'ObjectVariation[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IObjectVariation?> AdditionalVariations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionShaderPreset: 'AppearanceShaderExpressionPreset' in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// </remarks>
		IAppearanceShaderExpressionPreset? ExpressionShaderPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetBundle: 'BlueprintBundleReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true } }, Parents: null, AutoLoadBundles: null, ParentBlueprintBundleReference: null, Name: "", ContainsControllable: false } in Morrison.<br/>
		/// </remarks>
		IBlueprintBundleReference AssetBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColliderAsset: 'Asset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAsset? ColliderAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColliderSetAsset: 'ClothColliderSetAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IClothColliderSetAsset? ColliderSetAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetName: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string AssetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeTags: 'AppearanceCullTag[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		new IList<IAppearanceCullTag?> IncludeTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeTags: 'AppearanceCullTag[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		new IList<IAppearanceCullTag?> ExcludeTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderDrawOrderUserSlot: 'ShaderDrawOrderUserSlot' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 127 in Talladega.<br/>
		/// </remarks>
		ShaderDrawOrderUserSlot ShaderDrawOrderUserSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderDrawOrder: 'ShaderDrawOrder' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 31 in Talladega.<br/>
		/// </remarks>
		new ShaderDrawOrder ShaderDrawOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderDrawOrderSubOrder: 'ShaderDrawOrderSubOrder' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: -1 in Talladega.<br/>
		/// </remarks>
		new ShaderDrawOrderSubOrder ShaderDrawOrderSubOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
