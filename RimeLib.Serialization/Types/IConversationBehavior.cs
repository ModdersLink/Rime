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
	/// ConversationBehavior, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IConversationBehavior :
		IDataContainer
	{
		/// <remarks>
		/// Pose: 'PoseDefinition' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPoseDefinition? Pose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MainSubBehavior: 'ConversationSubBehavior' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IConversationSubBehavior? MainSubBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeakerSubBehavior: 'ConversationSubBehavior' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IConversationSubBehavior? SpeakerSubBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
