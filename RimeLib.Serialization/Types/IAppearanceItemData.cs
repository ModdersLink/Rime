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
	/// AppearanceItemData, declared in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IAppearanceItemData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// BlueprintBundleRefAssetNamePairs: 'BlueprintBundleRefAssetNamePair[]' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IBlueprintBundleRefAssetNamePair> BlueprintBundleRefAssetNamePairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slot: 'AppearanceSlot' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IAppearanceSlot? Slot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeTags: 'AppearanceCullTag[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<IAppearanceCullTag?> IncludeTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeTags: 'AppearanceCullTag[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<IAppearanceCullTag?> ExcludeTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptionalColliderHashList: 'UInt32[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<uint> OptionalColliderHashList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredColliderHashList: 'UInt32[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<uint> RequiredColliderHashList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasOptionalCollider: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// </remarks>
		bool HasOptionalCollider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'AppearanceItemParameters' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAppearanceItemParameters Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueprintBundleReferences: 'BlueprintBundleReference[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IBlueprintBundleReference> BlueprintBundleReferences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetNames: 'CString[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<string> AssetNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainShaderNodesEnable: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		bool TerrainShaderNodesEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
