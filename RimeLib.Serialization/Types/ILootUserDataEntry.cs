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
	/// LootUserDataEntry, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface ILootUserDataEntry
	{
		/// <remarks>
		/// Value: 'LootMetadataValue' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { EnumValue: { Item: null }, StringValue: "", FloatValue: 0.0, IntValue: 0 } in Glacier.<br/>
		/// </remarks>
		ILootMetadataValue Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
