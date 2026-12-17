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

/// <summary>Ps3ServiceSettings, in Havana, Warsaw.</summary>
public interface IPs3ServiceSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string PrimaryProductCode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ProductCode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Region { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPs3ServiceId TicketingService { get; set; }
}
