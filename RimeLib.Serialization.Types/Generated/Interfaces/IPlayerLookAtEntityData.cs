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

/// <summary>PlayerLookAtEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPlayerLookAtEntityData : IEntityData
{
	/// <summary>In Havana.</summary>
	bool ContinuousUpdate { get; set; }
	LinearTransform TargetTransform { get; set; }
}
