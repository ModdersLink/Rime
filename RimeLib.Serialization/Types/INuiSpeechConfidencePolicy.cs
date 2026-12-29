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
	/// NuiSpeechConfidencePolicy, declared in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface INuiSpeechConfidencePolicy :
		IDataContainer
	{
		/// <remarks>
		/// MinimumConfidence: 'Float32' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0.25 in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MinimumConfidence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SingleWordConfidence: 'Float32' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0.5 in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		float SingleWordConfidence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlatformSetup: 'NuiSpeechConfidencePlatformSetup' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		INuiSpeechConfidencePlatformSetup? PlatformSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
