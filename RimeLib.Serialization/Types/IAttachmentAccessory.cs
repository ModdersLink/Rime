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
	/// AttachmentAccessory, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IAttachmentAccessory
	{
		/// <remarks>
		/// Accessory: 'AttachmentAndIdentifier' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { IsKillSwitched: { SettingReference: { Item: null }, FallbackValue: false }, CategorizationTags: null, Attachment: null, Unlock: null } in Glacier.<br/>
		/// </remarks>
		IAttachmentAndIdentifier Accessory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecoratingAttachmentIds: 'UInt32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<uint> DecoratingAttachmentIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
