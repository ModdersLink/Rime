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

/// <summary>TabletCommanderTriggerActionMessage, in Warsaw.</summary>
public interface ITabletCommanderTriggerActionMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	byte ActionType { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MapMarkerId { get; set; }
	/// <summary>In Warsaw.</summary>
	uint PlayerId { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort X { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Y { get; set; }
}
