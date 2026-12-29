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
	/// VoiceOverConversationNodeConfigData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IVoiceOverConversationNodeConfigData :
		IVoiceOverNodeConfigData
	{
		/// <remarks>
		/// Conversation: 'VoiceOverConversationInfo' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { Groups: null, Tracks: null, Pronunciations: null, Relevancy: 10.0, QueueMode: 1, InterruptMode: 1, Priority: 0, LastSequenceIndex: 0 } in Beyond, Excalibur, { Groups: null, Tracks: null, Pronunciations: null, InterruptMode: 1, Priority: 0, QueueMode: 1, Relevancy: 10.0, LastSequenceIndex: 0 } in Casablanca, Contact, DAI, Genesis, Incom, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, { Pronunciations: null, Tracks: null, Groups: null, Relevancy: 10.0, Priority: 0, InterruptMode: 1, QueueMode: 1, LastSequenceIndex: 0 } in Dingo, { Pronunciations: null, Groups: null, Tracks: null, QueueMode: 1, InterruptMode: 1, Priority: 0, Relevancy: 10.0, LastSequenceIndex: 0 } in Dingo_1.0.32.5, { DynamicPriority: { TargetValue: null, TargetNode: null }, Groups: null, Tracks: null, Pronunciations: null, Relevancy: 10.0, Priority: 0, InterruptMode: 1, QueueMode: 1, _field_0x11b61d74: false, _field_0x953eac35: false, LastSequenceIndex: 0, UseDynamicPriority: false } in Glacier, { Groups: null, Tracks: null, Pronunciations: null, InterruptMode: 1, Priority: 0, QueueMode: 1, Relevancy: 10.0, TimeLines: null, LastSequenceIndex: 0 } in Havana, { Groups: null, Tracks: null, Pronunciations: null, InterruptMode: 1, Priority: 100, QueueMode: 1, Relevancy: 10.0, LastSequenceIndex: 0 } in Jupiter, { DynamicPriority: { TargetNode: null, TargetValue: null }, Groups: null, Pronunciations: null, Tracks: null, Priority: 0, Relevancy: 10.0, InterruptMode: 1, QueueMode: 1, UseDynamicPriority: false, LastSequenceIndex: 0 } in Kingston, { Tracks: null, Groups: null, Pronunciations: null, InterruptMode: 1, QueueMode: 1, Priority: 0, Relevancy: 10.0, LastSequenceIndex: 0 } in PVZGW3, { Pronunciations: null, Tracks: null, Groups: null, Priority: 0, QueueMode: 1, InterruptMode: 1, Relevancy: 10.0, LastSequenceIndex: 0 } in Roboto.<br/>
		/// </remarks>
		IVoiceOverConversationInfo Conversation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionMode: 'VoiceOverContainerConditionMode' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		VoiceOverContainerConditionMode ConditionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Probability: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 100.0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float Probability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrueRandom: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool TrueRandom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
