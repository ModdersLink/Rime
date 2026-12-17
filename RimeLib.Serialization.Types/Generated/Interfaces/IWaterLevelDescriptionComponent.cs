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

/// <summary>WaterLevelDescriptionComponent, in Havana, Warsaw.</summary>
public interface IWaterLevelDescriptionComponent : ILevelDescriptionComponent
{
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt MaxAmbientSimulationResolution { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt MaxSimulationCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt MaxVisibleWaterSurfaceCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt MinAmbientSimulationResolution { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt RenderGridHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt RenderGridWidth { get; set; }
}
