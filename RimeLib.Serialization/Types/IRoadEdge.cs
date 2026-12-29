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
	/// RoadEdge, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IRoadEdge :
		IDataContainer
	{
		/// <remarks>
		/// StartPoints: 'Vec2[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IVec2> StartPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// End: 'RoadNode2' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IRoadNode2? End
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Segments: 'RoadEdgeSegment[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRoadEdgeSegment?> Segments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lanes: 'RoadLane[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRoadLane> Lanes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Start: 'RoadNode2' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IRoadNode2? Start
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndPoints: 'Vec2[]' in Beyond, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IVec2> EndPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ID: 'UInt32' in Beyond, Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Roboto.<br/>
		/// Default: 0 in Beyond, Excalibur, Roboto.<br/>
		/// </remarks>
		uint ID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoadLayer: 'RoadLayer' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Roboto, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		RoadLayer RoadLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccessibleDirections: 'AccessibleDirections' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Roboto, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		AccessibleDirections AccessibleDirections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Speed: 'RoadSpeed' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Roboto, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 2 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		RoadSpeed Speed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrafficDensityScale: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Roboto, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		float TrafficDensityScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Distance: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Roboto, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		float Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Endpoints: 'Vec2[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IVec2> Endpoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
