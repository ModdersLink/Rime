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

/// <summary>SubtitleMessageEntityInfo, in Havana, Warsaw.</summary>
public interface ISubtitleMessageEntityInfo : IMessageEntityInfo
{
	/// <summary>In Havana, Warsaw.</summary>
	float DisplayTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MessageSid { get; set; }
	/// <summary>In Havana.</summary>
	uint Priority { get; set; }
}
