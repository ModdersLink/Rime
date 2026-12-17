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

/// <summary>RandomFloatEntityData, in Havana, Venice, Warsaw.</summary>
public interface IRandomFloatEntityData : IEntityData
{
	float Max { get; set; }
	float Min { get; set; }
	Realm Realm { get; set; }
}
