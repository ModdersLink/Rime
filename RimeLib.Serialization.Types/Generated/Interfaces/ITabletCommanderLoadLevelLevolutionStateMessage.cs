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

/// <summary>TabletCommanderLoadLevelLevolutionStateMessage, in Warsaw.</summary>
public interface ITabletCommanderLoadLevelLevolutionStateMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderLevolutionState> LevolutionStates { get; set; }
}
