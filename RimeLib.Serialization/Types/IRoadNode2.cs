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
	/// RoadNode2, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IRoadNode2 :
		IDataContainer
	{
		/// <remarks>
		/// LaneConnections: 'LaneConnectionData[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IList<ILaneConnectionData> LaneConnections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Roboto, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Excalibur, Roboto, { Right: { x: 1.0, y: 0.0, z: 0.0 }, Up: { x: 0.0, y: 1.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Trans: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Edges: 'RoadEdge[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRoadEdge?> Edges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Intersection: 'RoadIntersection' in Beyond, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Excalibur, Roboto.<br/>
		/// </remarks>
		IRoadIntersection? Intersection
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
		/// INTERSECTION: 'RoadIntersection' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IRoadIntersection? INTERSECTION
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
