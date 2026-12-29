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
	/// VoiceOverLanguageSettings, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// Default of SystemSettings.Name: "VoiceOverLanguageSettings" in Contact.<br/>
	/// </remarks>
	public interface IVoiceOverLanguageSettings :
		ISystemSettings
	{
		/// <remarks>
		/// FallbackLanguage: 'LocalizedLanguage' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ILocalizedLanguage? FallbackLanguage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Languages: 'VoiceOverLanguageDefinition[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IVoiceOverLanguageDefinition?> Languages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundlesList: 'VoiceOverLanguageBundlesList' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IVoiceOverLanguageBundlesList? BundlesList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
