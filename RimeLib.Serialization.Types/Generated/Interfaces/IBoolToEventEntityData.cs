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

/// <summary>BoolToEventEntityData, in Havana, Venice, Warsaw.</summary>
public interface IBoolToEventEntityData : IEntityData
{
	bool InitalEvent { get; set; }
	Realm Realm { get; set; }
	bool Value { get; set; }
}
