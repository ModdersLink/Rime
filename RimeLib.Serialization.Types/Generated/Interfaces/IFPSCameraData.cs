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

/// <summary>FPSCameraData, in Havana, Venice, Warsaw.</summary>
public interface IFPSCameraData : ITargetCameraData
{
	IBlurEffectData BlurEffectSettings { get; set; }
	float FOV { get; set; }
	ITurnEffectData TurnEffectSettings { get; set; }
}
