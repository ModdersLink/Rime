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
	/// CatalogItemDataResult, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ICatalogItemDataResult :
		IDataContainer
	{
		/// <remarks>
		/// ItemName: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string ItemName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetReference: 'AssetReference' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Partition: "00000000-0000-0000-0000-000000000000", Instance: "00000000-0000-0000-0000-000000000000" } in Glacier.<br/>
		/// </remarks>
		IAssetReference AssetReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
