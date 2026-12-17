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

/// <summary>CompareFloatEntityData, in Havana, Venice, Warsaw.</summary>
public interface ICompareFloatEntityData : IEntityData
{
	float A { get; set; }
	float B { get; set; }
	Realm Realm { get; set; }
	bool TriggerOnPropertyChange { get; set; }
	bool TriggerOnStart { get; set; }
}
