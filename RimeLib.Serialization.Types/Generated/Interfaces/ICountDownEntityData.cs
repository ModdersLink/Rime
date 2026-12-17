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

/// <summary>CountDownEntityData, in Havana, Venice, Warsaw.</summary>
public interface ICountDownEntityData : IEntityData
{
	Realm Realm { get; set; }
	bool RunOnce { get; set; }
	int StartValue { get; set; }
}
