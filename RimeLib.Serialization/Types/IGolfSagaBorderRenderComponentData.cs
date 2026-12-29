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
	/// GolfSagaBorderRenderComponentData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfSagaBorderRenderComponentData :
		IProceduralGeometryRenderableComponentBaseData
	{
		/// <remarks>
		/// BorderAppearance: 'SagaBorderAppearanceAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { TypedShaderPresets: null, PeripheralOpacity: 0.5, CurveSmoothness: 1.0, Radius: 0.1, HeightAboveTerrain: 0.15, InternalOpacity: 1.0, ClosedLoops: true } in Talladega.<br/>
		/// </remarks>
		ISagaBorderAppearanceAsset BorderAppearance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BorderSettings: 'SagaBorderPerformanceSettings' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { NumLinearSubSections: 20, NumTriangleStrips: 5, DebugGenerateTestbedData: false, DebugDrawBorderLine: false, Enable: true } in Talladega.<br/>
		/// </remarks>
		ISagaBorderPerformanceSettings BorderSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
