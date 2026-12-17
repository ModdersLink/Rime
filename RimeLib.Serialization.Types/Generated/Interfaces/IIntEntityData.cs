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

/// <summary>IntEntityData, in Havana, Venice, Warsaw.</summary>
public interface IIntEntityData : IEntityData
{
	int DefaultValue { get; set; }
	int IncDecValue { get; set; }
	Realm Realm { get; set; }
}
