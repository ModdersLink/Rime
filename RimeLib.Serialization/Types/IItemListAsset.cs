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
	/// ItemListAsset, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IItemListAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// LiteItems: 'LiteItemData[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<ILiteItemData> LiteItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetName: 'CString' in Beyond, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: "" in Beyond, Morrison.<br/>
		/// </remarks>
		string TargetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
