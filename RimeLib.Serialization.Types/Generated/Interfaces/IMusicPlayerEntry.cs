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

/// <summary>MusicPlayerEntry, in Havana, Warsaw.</summary>
public interface IMusicPlayerEntry : IAudioGraphNodePortGroup
{
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsEvent { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint TargetNameHash { get; set; }
}
