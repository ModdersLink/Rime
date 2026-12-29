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
	/// ChatWheelLayoutEntityData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IChatWheelLayoutEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of ChatWheelLayoutEntityData.MessageList, which differs between games.
		/// </summary>
		/// <remarks>
		/// IChatWheelMessageBroadcastAsset?: 'ChatWheelMessageBroadcastAsset' from Excalibur.<br/>
		/// IChatWeelMessageBroadcastAsset?: 'ChatWeelMessageBroadcastAsset' from Roboto.<br/>
		/// </remarks>
		public union MessageListUnion(IChatWheelMessageBroadcastAsset?, IChatWeelMessageBroadcastAsset?);

		/// <summary>
		/// The type of ChatWheelLayoutEntityData.DefaultLayout, which differs between games.
		/// </summary>
		/// <remarks>
		/// IChatWheelLayoutMessagesBroadcastAsset?: 'ChatWheelLayoutMessagesBroadcastAsset' from Excalibur.<br/>
		/// IChatWeelMessageBroadcastAsset?: 'ChatWeelMessageBroadcastAsset' from Roboto.<br/>
		/// </remarks>
		public union DefaultLayoutUnion(IChatWheelLayoutMessagesBroadcastAsset?, IChatWeelMessageBroadcastAsset?);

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
		/// DefaultLayout: 'ChatWheelLayoutMessagesBroadcastAsset' in Excalibur, 'ChatWeelMessageBroadcastAsset' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		DefaultLayoutUnion DefaultLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MessageId: 'UInt32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		uint MessageId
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

		/// <remarks>
		/// CategoryId: 'UInt32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		uint CategoryId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
