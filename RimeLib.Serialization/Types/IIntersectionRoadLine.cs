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
	/// IntersectionRoadLine, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IIntersectionRoadLine
	{
		/// <remarks>
		/// RoadLineData: 'RoadLine' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { LineColor: { x: 1.0, y: 1.0, z: 1.0 }, Gap: 5.0, EdgeMargin: 0.25, Angle: 45.0, LineType: 1, LineOffset: 0.0, Alignment: 1, Length: 2.0, Width: 0.25, LaneIndex: 0 } in Beyond, Excalibur, { LineColor: { x: 1.0, y: 1.0, z: 1.0 }, Length: 2.0, Width: 0.25, LineOffset: 0.0, EdgeMargin: 0.25, Gap: 5.0, LineType: 1, Alignment: 1, Angle: 45.0, LaneIndex: 0 } in Dingo, { LineColor: { X: 1.0, Y: 1.0, Z: 1.0 }, Angle: 45.0, Width: 0.25, Alignment: 1, Gap: 5.0, LineOffset: 0.0, Length: 2.0, LineType: 1, EdgeMargin: 0.25, LaneIndex: 0 } in Dingo_1.0.32.5, { LineColor: { x: 1.0, y: 1.0, z: 1.0 }, Length: 2.0, EdgeMargin: 0.25, LineType: 1, LineOffset: 0.0, Width: 0.25, Alignment: 1, Gap: 5.0, Angle: 45.0, LaneIndex: 0 } in Roboto.<br/>
		/// </remarks>
		IRoadLine RoadLineData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProfileMappingIndex: 'UInt8' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Roboto, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		byte ProfileMappingIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
