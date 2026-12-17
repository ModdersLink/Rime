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

/// <summary>FloatUnlockValuePair, in Havana, Venice, Warsaw.</summary>
public interface IFloatUnlockValuePair : IUnlockValuePair
{
	float DefaultValue { get; set; }
	float UnlockedValue { get; set; }
}
