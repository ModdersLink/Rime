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

/// <summary>AngleOfImpactData, in Havana, Venice, Warsaw.</summary>
public interface IAngleOfImpactData : IEbxSerializable
{
	bool Enabled { get; set; }
	float Zone12Delimiter { get; set; }
	float Zone1Multiplier { get; set; }
	float Zone23Delimiter { get; set; }
	float Zone2Multiplier { get; set; }
	float Zone3Multiplier { get; set; }
}
