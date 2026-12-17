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

/// <summary>OriginPresenceBackendData, in Havana, Warsaw.</summary>
public interface IOriginPresenceBackendData : IPresenceBackendData
{
	/// <summary>In Havana, Warsaw.</summary>
	List<string> CommerceCategories { get; set; }
	/// <summary>In Warsaw.</summary>
	bool PartySupportEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	OriginPartyType PartyType { get; set; }
	/// <summary>In Warsaw.</summary>
	int Timeout { get; set; }
}
