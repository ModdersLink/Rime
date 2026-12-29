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
	/// UIBundlesAsset, declared in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIBundlesAsset :
		IAsset
	{
		/// <remarks>
		/// UIBundleAssetStateList: 'UIBundleAssetState[]' in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IUIBundleAssetState> UIBundleAssetStateList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontCollectionLookups: 'FontCollectionLookupEntry[]' in DAI, Havana, Jupiter, MOHW, PVZGW1, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<IFontCollectionLookupEntry> FontCollectionLookups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootMovieClipPath: 'CString' in DAI, Havana, Jupiter, MOHW, PVZGW1, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Jupiter, MOHW, PVZGW1, Warsaw.<br/>
		/// Default: "" in DAI, Havana, Jupiter, MOHW, PVZGW1, Warsaw.<br/>
		/// </remarks>
		string RootMovieClipPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
