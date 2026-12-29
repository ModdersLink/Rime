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
	/// EncounterConfig, declared in Casablanca, Havana, Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Havana, Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IEncounterConfig
	{
		/// <remarks>
		/// Zones: 'EncounterZoneConfig[]' in Casablanca, Havana, Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Havana, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<IEncounterZoneConfig> Zones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxEngagingCount: 'UInt32' in Casablanca, Havana, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Tunguska, Walrus.<br/>
		/// Default: 32 in Casablanca, Havana, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		uint MaxEngagingCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCorridorAssignment: 'Boolean' in Casablanca, Havana, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Havana, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool UseCorridorAssignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
