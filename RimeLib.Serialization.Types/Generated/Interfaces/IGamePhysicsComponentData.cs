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

/// <summary>GamePhysicsComponentData, in Havana, Warsaw.</summary>
public interface IGamePhysicsComponentData : IPhysicsComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IEffectParameter> EffectParameters { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
}
