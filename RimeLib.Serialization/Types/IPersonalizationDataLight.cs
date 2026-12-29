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
	/// PersonalizationDataLight, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IPersonalizationDataLight :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ParameterLookup: 'PersonalizationParameterLookup' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ParameterDbKeys: null, ParameterIds: null } in Morrison.<br/>
		/// </remarks>
		IPersonalizationParameterLookup ParameterLookup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureAssetTable: 'PersonalizationTextureAssetTableEntry[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPersonalizationTextureAssetTableEntry> TextureAssetTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureBundleRefTable: 'BundleRefTable' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBundleRefTable? TextureBundleRefTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeavyAssetId: 'Guid' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Morrison.<br/>
		/// </remarks>
		Guid HeavyAssetId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
