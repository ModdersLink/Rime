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

/// <summary>TabletCommanderSelectedSquadChangedMessage, in Warsaw.</summary>
public interface ITabletCommanderSelectedSquadChangedMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	SquadId SelectedSquad { get; set; }
}
