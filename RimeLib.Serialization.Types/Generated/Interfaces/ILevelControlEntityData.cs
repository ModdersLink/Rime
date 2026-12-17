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

/// <summary>LevelControlEntityData, in Havana, Venice, Warsaw.</summary>
public interface ILevelControlEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string InclusionOptions { get; set; }
	string LevelToLoad { get; set; }
	bool RollCredits { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string StartPoint { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
