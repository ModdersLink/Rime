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
	/// LuaPreloadItemDataAsset, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ILuaPreloadItemDataAsset :
		IAsset
	{
		/// <remarks>
		/// LuaSlotPrefixToRemove: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "LoadoutSlot_" in Madden25.<br/>
		/// </remarks>
		string LuaSlotPrefixToRemove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LuaSlotFieldName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "slotName" in Madden25.<br/>
		/// </remarks>
		string LuaSlotFieldName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LuaItemFieldName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "itemName" in Madden25.<br/>
		/// </remarks>
		string LuaItemFieldName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
