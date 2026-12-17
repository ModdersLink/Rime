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

/// <summary>LightProbeVolumeData, in Havana, Venice, Warsaw.</summary>
public interface ILightProbeVolumeData : ISpatialEntityData
{
	float BlendDistance { get; set; }
	int Priority { get; set; }
	uint Xres { get; set; }
	uint Yres { get; set; }
	uint Zres { get; set; }
}
