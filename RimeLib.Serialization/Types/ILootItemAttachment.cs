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
	/// LootItemAttachment, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ILootItemAttachment :
		ILootItemBase
	{
		/// <remarks>
		/// PickupObjectBlueprint: 'ObjectBlueprint' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IObjectBlueprint? PickupObjectBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attachments: 'AttachmentCustomizationAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAttachmentCustomizationAsset?> Attachments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootItemAttachmentAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt LootItemAttachmentAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
