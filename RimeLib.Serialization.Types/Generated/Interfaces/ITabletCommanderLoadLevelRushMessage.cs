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

/// <summary>TabletCommanderLoadLevelRushMessage, in Warsaw.</summary>
public interface ITabletCommanderLoadLevelRushMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	byte CurrentCratesCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsAttacker { get; set; }
	/// <summary>In Warsaw.</summary>
	byte StartCratesCount { get; set; }
}
