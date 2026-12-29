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
	/// NuiSpeechSettings, declared in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
	/// Default of SystemSettings.Name: "NuiSpeech" in Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface INuiSpeechSettings :
		ISystemSettings
	{
		/// <remarks>
		/// DialectsConfiguration: 'NuiSpeechDialect[]' in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<INuiSpeechDialect?> DialectsConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultConfidencePolicy: 'NuiSpeechConfidencePolicySetup' in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		INuiSpeechConfidencePolicySetup? DefaultConfidencePolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
