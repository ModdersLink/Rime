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

/// <summary>StabilizerSettings, in Havana, Venice, Warsaw.</summary>
public interface IStabilizerSettings : IEbxSerializable
{
	bool Advanced { get; set; }
	StabilizerProperty Property { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Radius { get; set; }
	float Strength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Use2DRadiusTest { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseInputOverride { get; set; }
}
