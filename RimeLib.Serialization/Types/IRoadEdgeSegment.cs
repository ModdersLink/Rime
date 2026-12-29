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
	/// RoadEdgeSegment, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IRoadEdgeSegment :
		IDataContainer
	{
		/// <remarks>
		/// Edge: 'RoadEdge' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IRoadEdge? Edge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spline: 'RoadDistanceMappedCubicBezier' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { DistanceMapped: { MatrixForm: { Matrix: { m11: 1.0, m12: 0.0, m13: 0.0, m14: 0.0, m21: 0.0, m22: 1.0, m23: 0.0, m24: 0.0, m31: 0.0, m32: 0.0, m33: 1.0, m34: 0.0, m41: 0.0, m42: 0.0, m43: 0.0, m44: 1.0 } }, T0: 0.0, T1: 0.0, T2: 0.0, T3: 0.0, T4: 0.0, T5: 0.0, T6: 0.0, T7: 0.0 }, EndUpVec: { x: 0.0, y: 0.0, z: 0.0 }, StartUpVec: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Excalibur, Roboto, { DistanceMapped: { MatrixForm: { Matrix: { _field_0x0422cb55: 1.0, _field_0xc34c99ae: 0.0, _field_0xbd1a695a: 0.0, _field_0xf144a023: 0.0, _field_0xca92f3bf: 0.0, _field_0xb7f79fb4: 1.0, _field_0x322b95f8: 0.0, _field_0x66ad97c9: 0.0, _field_0xd210f7f2: 0.0, _field_0x7fe1a0b9: 0.0, _field_0x7d4ef825: 1.0, _field_0xae98960d: 0.0, _field_0xc23a2b33: 0.0, _field_0x89e505df: 0.0, _field_0x808b6d56: 0.0, _field_0x73bdc643: 1.0 } }, _field_0xe1393b6b: 0.0, _field_0x5c25a63e: 0.0, _field_0x36e0113b: 0.0, _field_0xcda39710: 0.0, _field_0xdd4000d7: 0.0, _field_0xa4eedf5b: 0.0, _field_0xc7a247cf: 0.0, _field_0x9ec1db3c: 0.0 }, _field_0x75d5c05c: { x: 0.0, y: 0.0, z: 0.0 }, _field_0x95b97bd3: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo, { DistanceMapped: { MatrixForm: { Matrix: { m11: 1.0, m12: 0.0, m13: 0.0, m14: 0.0, m21: 0.0, m22: 1.0, m23: 0.0, m24: 0.0, m31: 0.0, m32: 0.0, m33: 1.0, m34: 0.0, m41: 0.0, m42: 0.0, m43: 0.0, m44: 1.0 } }, T0: 0.0, T1: 0.0, T2: 0.0, T3: 0.0, T4: 0.0, T5: 0.0, T6: 0.0, T7: 0.0 }, StartUpVec: { X: 0.0, Y: 0.0, Z: 0.0 }, EndUpVec: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IRoadDistanceMappedCubicBezier Spline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReverseSpline: 'RoadDistanceMappedCubicBezier' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { DistanceMapped: { MatrixForm: { Matrix: { m11: 1.0, m12: 0.0, m13: 0.0, m14: 0.0, m21: 0.0, m22: 1.0, m23: 0.0, m24: 0.0, m31: 0.0, m32: 0.0, m33: 1.0, m34: 0.0, m41: 0.0, m42: 0.0, m43: 0.0, m44: 1.0 } }, T0: 0.0, T1: 0.0, T2: 0.0, T3: 0.0, T4: 0.0, T5: 0.0, T6: 0.0, T7: 0.0 }, EndUpVec: { x: 0.0, y: 0.0, z: 0.0 }, StartUpVec: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Excalibur, Roboto, { DistanceMapped: { MatrixForm: { Matrix: { _field_0x0422cb55: 1.0, _field_0xc34c99ae: 0.0, _field_0xbd1a695a: 0.0, _field_0xf144a023: 0.0, _field_0xca92f3bf: 0.0, _field_0xb7f79fb4: 1.0, _field_0x322b95f8: 0.0, _field_0x66ad97c9: 0.0, _field_0xd210f7f2: 0.0, _field_0x7fe1a0b9: 0.0, _field_0x7d4ef825: 1.0, _field_0xae98960d: 0.0, _field_0xc23a2b33: 0.0, _field_0x89e505df: 0.0, _field_0x808b6d56: 0.0, _field_0x73bdc643: 1.0 } }, _field_0xe1393b6b: 0.0, _field_0x5c25a63e: 0.0, _field_0x36e0113b: 0.0, _field_0xcda39710: 0.0, _field_0xdd4000d7: 0.0, _field_0xa4eedf5b: 0.0, _field_0xc7a247cf: 0.0, _field_0x9ec1db3c: 0.0 }, _field_0x75d5c05c: { x: 0.0, y: 0.0, z: 0.0 }, _field_0x95b97bd3: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo, { DistanceMapped: { MatrixForm: { Matrix: { m11: 1.0, m12: 0.0, m13: 0.0, m14: 0.0, m21: 0.0, m22: 1.0, m23: 0.0, m24: 0.0, m31: 0.0, m32: 0.0, m33: 1.0, m34: 0.0, m41: 0.0, m42: 0.0, m43: 0.0, m44: 1.0 } }, T0: 0.0, T1: 0.0, T2: 0.0, T3: 0.0, T4: 0.0, T5: 0.0, T6: 0.0, T7: 0.0 }, StartUpVec: { X: 0.0, Y: 0.0, Z: 0.0 }, EndUpVec: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IRoadDistanceMappedCubicBezier ReverseSpline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReverseLaneSplines: 'RoadDistanceMappedCubicBezier[]' in Beyond, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRoadDistanceMappedCubicBezier> ReverseLaneSplines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaneSplines: 'RoadDistanceMappedCubicBezier[]' in Beyond, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRoadDistanceMappedCubicBezier> LaneSplines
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
		/// _field_0xbd8f5570: 'RoadDistanceMappedCubicBezier[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IRoadDistanceMappedCubicBezier> _field_0xbd8f5570
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x76804afb: 'RoadDistanceMappedCubicBezier[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IRoadDistanceMappedCubicBezier> _field_0x76804afb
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
