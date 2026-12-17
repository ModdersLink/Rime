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

/// <summary>RadarScanActionData, in Warsaw.</summary>
public interface IRadarScanActionData : ICommanderActionBaseData
{
	/// <summary>In Warsaw.</summary>
	float ScanAreaPadding { get; set; }
	/// <summary>In Warsaw.</summary>
	RadarScanMode ScanMode { get; set; }
}
