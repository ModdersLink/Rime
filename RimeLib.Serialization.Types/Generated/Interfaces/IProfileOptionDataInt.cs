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

/// <summary>ProfileOptionDataInt, in Havana, Venice, Warsaw.</summary>
public interface IProfileOptionDataInt : IProfileOptionData
{
	int Max { get; set; }
	int Min { get; set; }
	int Step { get; set; }
	int Value { get; set; }
}
