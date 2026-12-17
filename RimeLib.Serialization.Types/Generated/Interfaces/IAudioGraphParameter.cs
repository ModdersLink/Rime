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

/// <summary>AudioGraphParameter, in Havana, Venice, Warsaw.</summary>
public interface IAudioGraphParameter : IDataContainer
{
	float DefaultValue { get; set; }
	uint NameHash { get; set; }
	ushort ValueIndex { get; set; }
}
