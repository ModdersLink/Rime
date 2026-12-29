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
	/// BFModBuilderEquipmentEnumValue, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFModBuilderEquipmentEnumValue :
		IModBuilderEnumValue
	{
		/// <remarks>
		/// LootItem: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt LootItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// equipment: 'EquipmentCustomizationAssetBase' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IEquipmentCustomizationAssetBase? equipment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attachments: 'BFModBuilderAttachmentEnumInfo[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFModBuilderAttachmentEnumInfo> Attachments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
