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
	/// PamStatsSettings, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// Default of SystemSettings.Name: "PamStats" in Pamplona.<br/>
	/// </remarks>
	public interface IPamStatsSettings :
		ISystemSettings
	{
		/// <remarks>
		/// PlayerStatsAsset: 'PamPlayerStatsAsset' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamPlayerStatsAsset? PlayerStatsAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NamedChallengesAsset: 'PamNamedChallengesAsset' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamNamedChallengesAsset? NamedChallengesAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LicenseConfig: 'LicenseConfiguration' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		ILicenseConfiguration LicenseConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
