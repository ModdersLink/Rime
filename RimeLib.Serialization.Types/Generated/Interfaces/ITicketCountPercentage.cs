///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>TicketCountPercentage, in Havana, Venice, Warsaw.</summary>
public interface ITicketCountPercentage : IEbxSerializable
{
	int MaxPercentOfTicketsLeft { get; set; }
	int TicketLossPerMin { get; set; }
}
