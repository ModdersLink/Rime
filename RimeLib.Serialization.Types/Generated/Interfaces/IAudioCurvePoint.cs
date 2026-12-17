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

/// <summary>AudioCurvePoint, in Havana, Venice, Warsaw.</summary>
public interface IAudioCurvePoint : IEbxSerializable
{
	float K { get; set; }
	float X { get; set; }
	float Y { get; set; }
}
