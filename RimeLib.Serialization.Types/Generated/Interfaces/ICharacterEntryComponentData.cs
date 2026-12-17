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

/// <summary>CharacterEntryComponentData, in Havana, Warsaw.</summary>
public interface ICharacterEntryComponentData : IEntryComponentData, IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	IAimingConstraintsData AimingConstraints { get; set; }
}
