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
	/// ItemCollectionAsset, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IItemCollectionAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Entries: 'ItemCollectionAssetEntry[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IItemCollectionAssetEntry> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomOrder: 'UInt32[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<uint> RandomOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollectionId: 'UInt32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		uint CollectionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
