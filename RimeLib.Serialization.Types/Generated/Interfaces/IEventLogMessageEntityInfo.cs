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

/// <summary>EventLogMessageEntityInfo, in Havana, Warsaw.</summary>
public interface IEventLogMessageEntityInfo : IMessageEntityInfo
{
	/// <summary>In Havana, Warsaw.</summary>
	bool IncludePlayerName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MessageSid { get; set; }
}
