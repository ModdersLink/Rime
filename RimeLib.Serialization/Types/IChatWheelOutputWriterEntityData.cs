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
	/// ChatWheelOutputWriterEntityData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IChatWheelOutputWriterEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of ChatWheelOutputWriterEntityData.DefaultLayout, which differs between games.
		/// </summary>
		/// <remarks>
		/// IChatWheelLayoutMessagesBroadcastAsset?: 'ChatWheelLayoutMessagesBroadcastAsset' from Excalibur.<br/>
		/// IChatWeelMessageBroadcastAsset?: 'ChatWeelMessageBroadcastAsset' from Roboto.<br/>
		/// </remarks>
		public union DefaultLayoutUnion(IChatWheelLayoutMessagesBroadcastAsset?, IChatWeelMessageBroadcastAsset?);

		/// <remarks>
		/// GameContextAsset: 'ChatWheelLayoutGameContextAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IChatWheelLayoutGameContextAsset? GameContextAsset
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
		/// MessagesAsset: 'ChatWheelMessageBroadcastAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IChatWheelMessageBroadcastAsset? MessagesAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
