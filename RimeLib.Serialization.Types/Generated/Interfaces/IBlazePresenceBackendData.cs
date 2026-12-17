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

/// <summary>BlazePresenceBackendData, in Havana, Venice, Warsaw.</summary>
public interface IBlazePresenceBackendData : IPresenceBackendData
{
	/// <summary>In Havana, Warsaw.</summary>
	string DefaultRoleName { get; set; }
	RefArray<IMatchmakingSession> MatchmakingSessions { get; set; }
	bool UseDemanglerService { get; set; }
}
