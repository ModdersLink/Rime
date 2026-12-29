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
	/// NuiSpeechTriggerEntityData, declared in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface INuiSpeechTriggerEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of NuiSpeechTriggerEntityData.Phrase, which differs between games.
		/// </summary>
		/// <remarks>
		/// INuiSpeechDirectPhrase?: 'NuiSpeechDirectPhrase' from Casablanca, Havana, PVZGW2, Tunguska, Warsaw.<br/>
		/// INuiSpeechEntityPhrase?: 'NuiSpeechEntityPhrase' from Genesis, Jupiter.<br/>
		/// XBoneSystemPhrase: 'XBoneSystemPhrase' from PVZGW1.<br/>
		/// </remarks>
		public union PhraseUnion(INuiSpeechDirectPhrase?, INuiSpeechEntityPhrase?, XBoneSystemPhrase);

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Phrase: 'NuiSpeechDirectPhrase' in Casablanca, Havana, PVZGW2, Tunguska, Warsaw, 'NuiSpeechEntityPhrase' in Genesis, Jupiter, 'XBoneSystemPhrase' in PVZGW1.<br/>
		/// Flags: none in Casablanca, Genesis, Havana, Jupiter, PVZGW2, Tunguska, Warsaw, Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0 in PVZGW1.<br/>
		/// </remarks>
		PhraseUnion Phrase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAtStart: 'Boolean' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool EnableAtStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grammar: 'NuiSpeechGrammarAsset' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		INuiSpeechGrammarAsset? Grammar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventType: 'ScreenActionInputEventType' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0 in Genesis, Jupiter.<br/>
		/// </remarks>
		ScreenActionInputEventType EventType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
