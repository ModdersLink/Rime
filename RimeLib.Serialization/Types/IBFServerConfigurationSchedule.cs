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
	/// BFServerConfigurationSchedule, declared in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IBFServerConfigurationSchedule
	{
		/// <remarks>
		/// Licenses: 'CString[]' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<string> Licenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Levels: 'CString[]' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<string> Levels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Data: 'BFServerConfigurationData' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska, Venice, Blittable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: { ScoreMultiplier: 1, LicenseExemptExperiences: "", LicenseExemptLevels: "", EnforceSpectatorLevelLicenseCheck: false } in Casablanca, { ScoreMultiplier: 1 } in Havana, PVZGW1, Warsaw, { LicenseExemptLevels: "", ScoreMultiplier: 1, EnforceSpectatorLevelLicenseCheck: false } in Kingston, { ScoreMultiplier: 1, LicenseExemptExperiences: "", LicenseExemptLevels: "", PremiumFriendsFeatureEnabled: false, PremiumTrialFeatureEnabled: false, EnforceSpectatorLevelLicenseCheck: false } in Tunguska, { ScoreMultiplier: 1, Licenses: "" } in Venice.<br/>
		/// </remarks>
		IBFServerConfigurationData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
