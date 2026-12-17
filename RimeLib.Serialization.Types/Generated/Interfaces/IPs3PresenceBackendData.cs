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

/// <summary>Ps3PresenceBackendData, in Havana, Venice, Warsaw.</summary>
public interface IPs3PresenceBackendData : IPresenceBackendData
{
	string CommunicationId { get; set; }
	string CommunicationSignature { get; set; }
	List<IPs3ParentalLockAgeSettings> ParentalLockAgeSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IPs3ServiceSettings> ServiceSettings { get; set; }
	/// <summary>In Venice.</summary>
	List<IPs3SkuSettings> SkuSettings { get; set; }
}
