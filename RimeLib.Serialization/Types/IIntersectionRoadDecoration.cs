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
	/// IntersectionRoadDecoration, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IIntersectionRoadDecoration
	{
		/// <remarks>
		/// RoadDecorationData: 'RoadDecoration' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Color: { x: 1.0, y: 1.0, z: 1.0 }, Offset: { x: 0.0, y: 0.01, z: 0.0 }, Scale: { x: 1.0, y: 1.0, z: 1.0 }, Rotation: 0.0, Distance: 0.0, LaneIndex: 0 } in Beyond, Excalibur, { Offset: { x: 0.0, y: 0.01, z: 0.0 }, Scale: { x: 1.0, y: 1.0, z: 1.0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, Distance: 0.0, Rotation: 0.0, LaneIndex: 0 } in Dingo, { Offset: { X: 0.0, Y: 0.01, Z: 0.0 }, Scale: { X: 1.0, Y: 1.0, Z: 1.0 }, Color: { X: 1.0, Y: 1.0, Z: 1.0 }, Rotation: 0.0, Distance: 0.0, LaneIndex: 0 } in Dingo_1.0.32.5, { Scale: { x: 1.0, y: 1.0, z: 1.0 }, Color: { x: 1.0, y: 1.0, z: 1.0 }, Offset: { x: 0.0, y: 0.01, z: 0.0 }, Distance: 0.0, Rotation: 0.0, LaneIndex: 0 } in Roboto.<br/>
		/// </remarks>
		IRoadDecoration RoadDecorationData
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
