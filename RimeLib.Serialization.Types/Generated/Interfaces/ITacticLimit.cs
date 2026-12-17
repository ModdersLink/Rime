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

/// <summary>TacticLimit, in Havana.</summary>
public interface ITacticLimit : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	int Count { get; set; }
	/// <summary>In Havana.</summary>
	TacticsType Tactic { get; set; }
}
