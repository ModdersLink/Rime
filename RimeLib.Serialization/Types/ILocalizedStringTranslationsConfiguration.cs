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
	/// LocalizedStringTranslationsConfiguration, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface ILocalizedStringTranslationsConfiguration :
		IAsset
	{
		/// <remarks>
		/// TextTableSubPaths: 'CString[]' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IList<string> TextTableSubPaths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalSettings: 'LocalizedStringTranslationsConfigurationSettings' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		ILocalizedStringTranslationsConfigurationSettings? GlobalSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextTableRootDir: 'CString' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: "" in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		string TextTableRootDir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LanguagesToBundlesList: 'LanguageBundlesListEntry[]' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IList<ILanguageBundlesListEntry> LanguagesToBundlesList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Languages: 'LocalizedLanguage[]' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IList<ILocalizedLanguage?> Languages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuperbundleName: 'CString' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: "" in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		string SuperbundleName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleName: 'CString' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: "" in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		string BundleName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuperbundleIsOptional: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: false in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool SuperbundleIsOptional
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
