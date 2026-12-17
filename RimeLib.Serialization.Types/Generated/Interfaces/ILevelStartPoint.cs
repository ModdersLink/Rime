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

/// <summary>LevelStartPoint, in Havana, Warsaw.</summary>
public interface ILevelStartPoint : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	List<string> AutoloadSublevels { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsDefault { get; set; }
	/// <summary>In Havana.</summary>
	bool IsDevelopmentOnly { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Name { get; set; }
}
