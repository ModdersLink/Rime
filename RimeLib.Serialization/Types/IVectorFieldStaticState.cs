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
	/// VectorFieldStaticState, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IVectorFieldStaticState
	{
		/// <summary>
		/// The type of VectorFieldStaticState.Data, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVectorFieldData?: 'VectorFieldData' from Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// IVectorFieldBaseData: 'VectorFieldBaseData' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union DataUnion(IVectorFieldData?, IVectorFieldBaseData);

		/// <remarks>
		/// Data: 'VectorFieldData' in Beyond, Excalibur, Kingston, Morrison, Talladega, 'VectorFieldBaseData' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Variation: { _field_0x8eb30001: { x: 0.1, y: 0.1, z: 0.1 }, _field_0x296cc6b8: { x: 10.0, y: 10.0, z: 10.0 }, TemporalCurlPeriod: 2.0, MagnitudeVariationPercentage: 10.0, Enable: false }, _field_0xbb7c2dcb: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, _field_0x7f7c85ff: { x: 0.0, y: 0.0, z: 0.0 }, _field_0xf5ad4d85: { x: 0.0, y: 0.0, z: 0.0 }, _field_0x27963b2f: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, _field_0x776ff282: { x: 0.0, y: 0.0, z: 0.0 }, _field_0xc7340426: { x: 0.0, y: 0.0, z: 0.0 }, BottomRadiusPercentage: 100.0, Tags: 1, Magnitude: 1.0 } in Dingo, { Variation: { SpatialCurlPeriod: { X: 10.0, Y: 10.0, Z: 10.0 }, CurlMultiplier: { X: 0.1, Y: 0.1, Z: 0.1 }, TemporalCurlPeriod: 2.0, MagnitudeVariationPercentage: 10.0, Enable: false }, XAxisDirection: { X: 0.0, Y: 0.0, Z: 0.0 }, OriginDirection: { X: 0.0, Y: 0.0, Z: 0.0 }, HeightAttenuation: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, ZAxisDirection: { X: 0.0, Y: 0.0, Z: 0.0 }, RadialAttenuation: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, YAxisDirection: { X: 0.0, Y: 0.0, Z: 0.0 }, Magnitude: 1.0, Tags: 1, BottomRadiusPercentage: 100.0 } in Dingo_1.0.32.5, { Variation: { CurlMultiplier: { x: 0.1, y: 0.1, z: 0.1 }, SpatialCurlPeriod: { x: 10.0, y: 10.0, z: 10.0 }, MagnitudeVariationPercentage: 10.0, TemporalCurlPeriod: 2.0, Enable: false }, YAxisDirection: { x: 0.0, y: 0.0, z: 0.0 }, XAxisDirection: { x: 0.0, y: 0.0, z: 0.0 }, RadialAttenuation: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, ZAxisDirection: { x: 0.0, y: 0.0, z: 0.0 }, HeightAttenuation: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, OriginDirection: { x: 0.0, y: 0.0, z: 0.0 }, BottomRadiusPercentage: 100.0, Tags: 1, Magnitude: 1.0 } in FC25, FC26, Madden25, Madden26, { Variation: { CurlMultiplier: { X: 0.1, Y: 0.1, Z: 0.1 }, SpatialCurlPeriod: { X: 10.0, Y: 10.0, Z: 10.0 }, TemporalCurlPeriod: 2.0, MagnitudeVariationPercentage: 10.0, Enable: false }, XAxisDirection: { X: 0.0, Y: 0.0, Z: 0.0 }, YAxisDirection: { X: 0.0, Y: 0.0, Z: 0.0 }, OriginDirection: { X: 0.0, Y: 0.0, Z: 0.0 }, ZAxisDirection: { X: 0.0, Y: 0.0, Z: 0.0 }, HeightAttenuation: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, RadialAttenuation: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, BottomRadiusPercentage: 100.0, Magnitude: 1.0, Tags: 1 } in Glacier.<br/>
		/// </remarks>
		DataUnion Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shape: 'VectorFieldShape' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		VectorFieldShape Shape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
