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

/// <summary>CompareEntityData, in Havana, Venice, Warsaw.</summary>
public interface ICompareEntityData : IEntityData
{
	float FloatIn0 { get; set; }
	float FloatIn1 { get; set; }
	int IntIn0 { get; set; }
	int IntIn1 { get; set; }
	CompareOp Operator { get; set; }
	Realm Realm { get; set; }
}
