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
	/// NuiSpeechConfidencePlatformPolicy, declared in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface INuiSpeechConfidencePlatformPolicy :
		IDataContainer
	{
		/// <remarks>
		/// Platform: 'GamePlatform' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		GamePlatform Platform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPolicy: 'NuiSpeechConfidencePolicy' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		INuiSpeechConfidencePolicy? DefaultPolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DialectPolicies: 'NuiSpeechConfidenceDialectPolicy[]' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<INuiSpeechConfidenceDialectPolicy?> DialectPolicies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
