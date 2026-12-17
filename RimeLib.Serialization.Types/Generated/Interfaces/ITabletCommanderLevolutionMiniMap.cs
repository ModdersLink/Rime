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

/// <summary>TabletCommanderLevolutionMiniMap, in Warsaw.</summary>
public interface ITabletCommanderLevolutionMiniMap : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	bool IsPatch { get; set; }
	/// <summary>In Warsaw.</summary>
	float Size { get; set; }
	/// <summary>In Warsaw.</summary>
	string Tag { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort X { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Y { get; set; }
}
