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

/// <summary>Or4EntityData, in Havana, Venice, Warsaw.</summary>
public interface IOr4EntityData : IEntityData
{
	bool In1 { get; set; }
	bool In2 { get; set; }
	bool In3 { get; set; }
	bool In4 { get; set; }
	Realm Realm { get; set; }
}
