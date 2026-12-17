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

/// <summary>HitReactionComponentData, in Havana, Venice, Warsaw.</summary>
public interface IHitReactionComponentData : IComponentData
{
	bool Enabled { get; set; }
	IHitReactionComponentBinding HitReactionBinding { get; set; }
}
