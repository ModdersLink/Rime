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

/// <summary>TabletCommanderNetworkState, in Warsaw.</summary>
public interface ITabletCommanderNetworkState : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint Id { get; set; }
	/// <summary>In Warsaw.</summary>
	byte Rotation { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort X { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Y { get; set; }
}
