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

/// <summary>AntEnumeration, in Havana, Venice, Warsaw.</summary>
public interface IAntEnumeration : IDataContainer
{
	IAntRef AntAsset { get; set; }
	int Value { get; set; }
}
