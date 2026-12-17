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

/// <summary>TraceActionData, in Havana.</summary>
public interface ITraceActionData : ICommanderActionBaseData
{
	/// <summary>In Havana.</summary>
	float ScanAnimationDuration { get; set; }
	/// <summary>In Havana.</summary>
	float ScanAreaPadding { get; set; }
	/// <summary>In Havana.</summary>
	RadarScanMode ScanMode { get; set; }
	/// <summary>In Havana.</summary>
	int ScanNumberOfHVTHighlights { get; set; }
	/// <summary>In Havana.</summary>
	float ScanSubroutineSpotDuration { get; set; }
}
