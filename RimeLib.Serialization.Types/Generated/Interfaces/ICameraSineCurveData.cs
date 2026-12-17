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

/// <summary>CameraSineCurveData, in Havana, Venice, Warsaw.</summary>
public interface ICameraSineCurveData : IEbxSerializable
{
	float Amplitude { get; set; }
	float Frequency { get; set; }
	float PhaseShift { get; set; }
}
