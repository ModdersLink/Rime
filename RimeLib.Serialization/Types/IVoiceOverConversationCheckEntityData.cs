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
	/// VoiceOverConversationCheckEntityData, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IVoiceOverConversationCheckEntityData :
		IEntityData
	{
		/// <remarks>
		/// QueueGroup: 'VoiceOverConversationQueueGroup' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		IVoiceOverConversationQueueGroup? QueueGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContinuousUpdate: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool ContinuousUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
