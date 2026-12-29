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
	/// VoiceOverConversationAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IVoiceOverConversationAsset :
		IAsset
	{
		/// <remarks>
		/// Conversation: 'VoiceOverConversationInfo' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { DynamicPriority: { TargetValue: null, TargetNode: null }, Groups: null, Tracks: null, Pronunciations: null, Relevancy: 10.0, Priority: 0, InterruptMode: 1, QueueMode: 1, _field_0x11b61d74: false, _field_0x953eac35: false, LastSequenceIndex: 0, UseDynamicPriority: false } in Glacier.<br/>
		/// </remarks>
		IVoiceOverConversationInfo Conversation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x298f4d2e: 'VoiceOverConversationQueueGroup[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IVoiceOverConversationQueueGroup?> _field_0x298f4d2e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc319eded: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xc319eded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
