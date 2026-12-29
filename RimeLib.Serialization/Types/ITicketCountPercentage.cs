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
	/// TicketCountPercentage, declared in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Havana, PVZGW1, Tunguska, Warsaw, ValueType in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface ITicketCountPercentage
	{
		/// <remarks>
		/// MaxPercentOfTicketsLeft: 'Int32' in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 100 in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int MaxPercentOfTicketsLeft
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicketLossPerMin: 'Int32' in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 10 in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int TicketLossPerMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
