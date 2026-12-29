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
	/// LocalizedStringTranslationsSettingsConfigurationList, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface ILocalizedStringTranslationsSettingsConfigurationList :
		IAsset
	{
		/// <remarks>
		/// Configurations: 'LocalizedStringTranslationsSettingsConfiguration[]' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IList<ILocalizedStringTranslationsSettingsConfiguration?> Configurations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
