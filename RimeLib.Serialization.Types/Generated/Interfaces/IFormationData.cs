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

/// <summary>FormationData, in Venice.</summary>
public interface IFormationData : IGameDataContainer
{
	/// <summary>In Venice.</summary>
	string Name { get; set; }
	/// <summary>In Venice.</summary>
	List<Vec3> Positions { get; set; }
}
