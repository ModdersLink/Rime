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

/// <summary>TabletCommanderRankGainedMessage, in Warsaw.</summary>
public interface ITabletCommanderRankGainedMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	byte NewRank { get; set; }
	/// <summary>In Warsaw.</summary>
	byte OldRank { get; set; }
}
