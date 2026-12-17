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

/// <summary>AudioGraphNodePort, in Havana, Venice, Warsaw.</summary>
public interface IAudioGraphNodePort : IEbxSerializable
{
	bool IsConnected { get; set; }
	float UnconnectedValue { get; set; }
	ushort ValueIndex { get; set; }
}
