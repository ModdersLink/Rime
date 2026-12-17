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

/// <summary>StatusUpdateMessageEntityInfo, in Havana.</summary>
public interface IStatusUpdateMessageEntityInfo : IMessageEntityInfo
{
	/// <summary>In Havana.</summary>
	float DisplayTime { get; set; }
	/// <summary>In Havana.</summary>
	string MessageSid { get; set; }
	/// <summary>In Havana.</summary>
	bool UsePlayerName { get; set; }
}
