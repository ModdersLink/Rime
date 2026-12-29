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
	/// LocalizedLanguage, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface ILocalizedLanguage :
		IAsset
	{
		/// <summary>
		/// The type of LocalizedLanguage.DisplayName, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Beyond, Morrison.<br/>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact, DAI.<br/>
		/// </remarks>
		public union DisplayNameUnion(IBWLocalizedStringReference, ILocalizedStringReference);

		/// <remarks>
		/// GrammarRequirements: 'LanguageGrammarRequirements' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: { NounGenders: null, NounNumbers: null, Capitalization: 0, InitialVowelDeclinesPreviousModifier: false } in Beyond, Contact, DAI, { NounNumbers: null, NounGenders: null, Capitalization: 0, InitialVowelDeclinesPreviousModifier: false } in Morrison.<br/>
		/// </remarks>
		ILanguageGrammarRequirements GrammarRequirements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LanguageLocaleCode: 'CString' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: "" in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		string LanguageLocaleCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Language: 'LanguageFormat' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		LanguageFormat Language
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'BWLocalizedStringReference' in Beyond, Morrison, 'LocalizedStringReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		DisplayNameUnion DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
