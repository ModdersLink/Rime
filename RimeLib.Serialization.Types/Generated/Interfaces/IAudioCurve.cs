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

/// <summary>AudioCurve, in Havana, Venice, Warsaw.</summary>
public interface IAudioCurve : IEbxSerializable
{
	AudioCurveType CurveType { get; set; }
	List<IAudioCurvePoint> Points { get; set; }
}
