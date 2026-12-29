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
	/// GrantItemsEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IGrantItemsEntityData :
		IEntityData
	{
		/// <remarks>
		/// Items: 'GrantedItemData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IGrantedItemData> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemList: 'GrantedItemDataList' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IGrantedItemDataList? ItemList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
