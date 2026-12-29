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
	/// BlueprintAndVariationPair, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IBlueprintAndVariationPair :
		IAsset
	{
		/// <summary>
		/// The type of BlueprintAndVariationPair.BaseAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IAsset?: 'Asset' from NFS12, Venice.<br/>
		/// </remarks>
		public union BaseAssetUnion(IDataContainer?, IAsset?);

		/// <summary>
		/// The type of BlueprintAndVariationPair.Variation, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IObjectVariation?: 'ObjectVariation' from NFS12, Venice.<br/>
		/// </remarks>
		public union VariationUnion(IDataContainer?, IObjectVariation?);

		/// <remarks>
		/// BaseAsset: 'DataContainer' in MOHW, 'Asset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		BaseAssetUnion BaseAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variation: 'DataContainer' in MOHW, 'ObjectVariation' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		VariationUnion Variation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
