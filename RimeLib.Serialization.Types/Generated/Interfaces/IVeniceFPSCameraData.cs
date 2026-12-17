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

/// <summary>VeniceFPSCameraData, in Havana, Venice, Warsaw.</summary>
public interface IVeniceFPSCameraData : IFPSCameraData
{
	float SuppressionBlurAmountMultiplier { get; set; }
	float SuppressionBlurSizeMultiplier { get; set; }
}
