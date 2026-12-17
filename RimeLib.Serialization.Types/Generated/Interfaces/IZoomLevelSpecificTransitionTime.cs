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

/// <summary>ZoomLevelSpecificTransitionTime, in Havana, Venice, Warsaw.</summary>
public interface IZoomLevelSpecificTransitionTime : IEbxSerializable
{
	float FovTransitionTime { get; set; }
	int FromZoomLevel { get; set; }
	int ToZoomLevel { get; set; }
	float ZoomTransitionTime { get; set; }
}
