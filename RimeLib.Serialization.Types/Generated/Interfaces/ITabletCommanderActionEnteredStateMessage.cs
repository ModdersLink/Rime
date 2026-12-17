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

/// <summary>TabletCommanderActionEnteredStateMessage, in Warsaw.</summary>
public interface ITabletCommanderActionEnteredStateMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	ITabletCommanderActionState ActionState { get; set; }
}
