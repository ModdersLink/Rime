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

/// <summary>EventCompareGateEntityData, in Venice, Warsaw.</summary>
public interface IEventCompareGateEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	EventCompareGateType CompareType { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Value { get; set; }
}
