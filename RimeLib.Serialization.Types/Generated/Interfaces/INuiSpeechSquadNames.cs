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

/// <summary>NuiSpeechSquadNames, in Warsaw.</summary>
public interface INuiSpeechSquadNames : IAsset
{
	/// <summary>In Warsaw.</summary>
	string SidPrefix { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> SquadNames { get; set; }
}
