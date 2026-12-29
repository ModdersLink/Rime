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
	/// ChatWheelMessagesItemProviderEntityData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IChatWheelMessagesItemProviderEntityData :
		IMenuPanelItemProviderEntityData
	{
		/// <summary>
		/// The type of ChatWheelMessagesItemProviderEntityData.MessageList, which differs between games.
		/// </summary>
		/// <remarks>
		/// IChatWheelMessageBroadcastAsset?: 'ChatWheelMessageBroadcastAsset' from Excalibur.<br/>
		/// IChatWeelMessageBroadcastAsset?: 'ChatWeelMessageBroadcastAsset' from Roboto.<br/>
		/// </remarks>
		public union MessageListUnion(IChatWheelMessageBroadcastAsset?, IChatWeelMessageBroadcastAsset?);

		/// <remarks>
		/// MessageList: 'ChatWheelMessageBroadcastAsset' in Excalibur, 'ChatWeelMessageBroadcastAsset' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		MessageListUnion MessageList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryId: 'UInt32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		uint CategoryId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MessageSlotIndex: 'Int32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		int MessageSlotIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
