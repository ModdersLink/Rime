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

/// <summary>RetriggerEntry, in Havana.</summary>
public interface IRetriggerEntry : IAudioGraphNodePortGroup
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort TriggerOut { get; set; }
}
