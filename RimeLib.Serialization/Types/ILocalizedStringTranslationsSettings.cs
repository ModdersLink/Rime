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
	/// LocalizedStringTranslationsSettings, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// Default of SystemSettings.Name: "LocalizedStringTranslationsSettings" in Contact.<br/>
	/// </remarks>
	public interface ILocalizedStringTranslationsSettings :
		ISystemSettings
	{
		/// <remarks>
		/// ConfigurationList: 'LocalizedStringTranslationsSettingsConfigurationList' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		ILocalizedStringTranslationsSettingsConfigurationList? ConfigurationList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
