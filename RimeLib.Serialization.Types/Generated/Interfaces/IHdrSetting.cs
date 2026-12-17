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

/// <summary>HdrSetting, in Havana, Venice, Warsaw.</summary>
public interface IHdrSetting : IDataContainer
{
	float AllowedOvershoot { get; set; }
	float CompressFactor { get; set; }
	float DischargeFactor { get; set; }
	float Headroom { get; set; }
	float MaxAllowedEnergy { get; set; }
	float WindowBottomAttackTime { get; set; }
	float WindowBottomReleaseTime { get; set; }
	float WindowMinBottom { get; set; }
	float WindowMinTop { get; set; }
	float WindowSize { get; set; }
	float WindowTopAttackTime { get; set; }
	float WindowTopMaxReleaseTime { get; set; }
	float WindowTopMinReleaseTime { get; set; }
	IAudioCurve WindowTopReleaseTimeCurve { get; set; }
}
