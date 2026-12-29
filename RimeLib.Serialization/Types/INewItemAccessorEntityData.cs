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
	/// NewItemAccessorEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface INewItemAccessorEntityData :
		IEntityData
	{
		/// <remarks>
		/// FilterItemType: 'TypeInfoRef' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// Default: { TypeInfo: null, Asset: null } in Roboto.<br/>
		/// </remarks>
		ITypeInfoRef FilterItemType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterRootItem: 'ItemWrt' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IItemWrt? FilterRootItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemovedItems: 'ItemVectorWrt' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IItemVectorWrt? RemovedItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewItems: 'ItemVectorWrt' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IItemVectorWrt? NewItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
