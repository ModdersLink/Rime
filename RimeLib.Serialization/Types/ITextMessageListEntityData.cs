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
	/// TextMessageListEntityData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface ITextMessageListEntityData :
		IEntityData
	{
		/// <remarks>
		/// ChatSignalToAdd: 'TextMessageChatSignal' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: { TextMessageText: "", SpeakerMoral: "", SpeakerName: "", SpeakerRole: "", SpeakerPersonality: "", Length: 0.0, SpeakerPortraitID: 0, IsUserText: false } in Madden26.<br/>
		/// </remarks>
		ITextMessageChatSignal ChatSignalToAdd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
