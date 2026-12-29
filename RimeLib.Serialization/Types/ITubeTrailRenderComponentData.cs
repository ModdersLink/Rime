///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// TubeTrailRenderComponentData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface ITubeTrailRenderComponentData :
		IProceduralGeometryRenderableComponentBaseData
	{
		/// <remarks>
		/// RenderParameters: 'TubeTrailRenderParameters' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { ColorEnd: { x: 1.0, y: 1.0, z: 0.0, w: 0.0 }, StreakTint: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, ColorStart: { x: 1.0, y: 1.0, z: 0.0, w: 1.0 }, NumDataPoints: 512, StreakVScale: 1.0, TimeToLive: 2.0, FalloffLength: 1.0, SplineSmoothness: 0.9, RadiusStabilizerScaling: 4.0, StreakUScale: 1.0, OverallFalloffStrength: 2.0, EdgeFalloffStrength: 5.0, MinLength: 0.0, TubeWidth: 0.03, StreakAnimSpeed: -1.0, RadiusStabilizerFalloff: 2000.0, MaxLength: 2.0, FrontFalloffStrength: 3.0, NumSplineSections: 1 } in Talladega.<br/>
		/// </remarks>
		ITubeTrailRenderParameters RenderParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
