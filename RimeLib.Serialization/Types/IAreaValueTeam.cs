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
	/// AreaValueTeam, declared in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Contact, Havana, PVZGW1, Tunguska, Warsaw, ValueType in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IAreaValueTeam
	{
		/// <remarks>
		/// AreaValue: 'Int32' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 100 in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int AreaValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team: 'TeamId' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw, none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		TeamId Team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
