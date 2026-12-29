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
	/// NuiSpeechSetupEntityData, declared in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface INuiSpeechSetupEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of NuiSpeechSetupEntityData.Configuration, which differs between games.
		/// </summary>
		/// <remarks>
		/// INuiSpeechLevelConfiguration?: 'NuiSpeechLevelConfiguration' from Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// INuiSpeechConfiguration?: 'NuiSpeechConfiguration' from Genesis, Jupiter.<br/>
		/// </remarks>
		public union ConfigurationUnion(INuiSpeechLevelConfiguration?, INuiSpeechConfiguration?);

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Configuration: 'NuiSpeechLevelConfiguration' in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, 'NuiSpeechConfiguration' in Genesis, Jupiter.<br/>
		/// Flags: none in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		ConfigurationUnion Configuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceDialectSetting: 'Boolean' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool ForceDialectSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
