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
	/// CompanionSettings, declared in Incom, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "Companion" in Whiteshark.<br/>
	/// </remarks>
	public interface ICompanionSettings :
		ISystemSettings
	{
		/// <remarks>
		/// PromoLandingPagePath: 'CString' in Incom, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: "" in Incom, Whiteshark.<br/>
		/// </remarks>
		string PromoLandingPagePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platforms: 'CompanionPlatform[]' in Incom, Whiteshark.<br/>
		/// Flags: none in Incom, Whiteshark.<br/>
		/// </remarks>
		IList<ICompanionPlatform> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PromoLandingPageDomains: 'CompanionPromoDomainsForEnviroment[]' in Incom, Whiteshark.<br/>
		/// Flags: none in Incom, Whiteshark.<br/>
		/// </remarks>
		IList<ICompanionPromoDomainsForEnviroment> PromoLandingPageDomains
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PromoPlatforms: 'CompanionPromoPlatform[]' in Incom, Whiteshark.<br/>
		/// Flags: none in Incom, Whiteshark.<br/>
		/// </remarks>
		IList<ICompanionPromoPlatform> PromoPlatforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
