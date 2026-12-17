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

/// <summary>MatchmakingSession, in Havana, Venice, Warsaw.</summary>
public interface IMatchmakingSession : IDataContainer
{
	IMatchmakingCriteria Criteria { get; set; }
	uint DurationMs { get; set; }
	MatchmakingSessionMode Mode { get; set; }
	RefArray<IMatchmakingModifier> Modifiers { get; set; }
	CtrRef<IMatchmakingSession> OnNotFound { get; set; }
}
