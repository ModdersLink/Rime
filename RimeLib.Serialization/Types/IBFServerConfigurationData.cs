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
	/// BFServerConfigurationData, declared in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston, Tunguska, Venice, Blittable | ValueType in Havana, PVZGW1, Warsaw.<br/>
	/// </remarks>
	public interface IBFServerConfigurationData
	{
		/// <remarks>
		/// ScoreMultiplier: 'UInt32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		uint ScoreMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LicenseExemptExperiences: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string LicenseExemptExperiences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LicenseExemptLevels: 'CString' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: "" in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		string LicenseExemptLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnforceSpectatorLevelLicenseCheck: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool EnforceSpectatorLevelLicenseCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PremiumFriendsFeatureEnabled: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool PremiumFriendsFeatureEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PremiumTrialFeatureEnabled: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool PremiumTrialFeatureEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Licenses: 'CString' in Venice.<br/>
		/// Flags: LayoutImmutable in Venice.<br/>
		/// Default: "" in Venice.<br/>
		/// </remarks>
		string Licenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
