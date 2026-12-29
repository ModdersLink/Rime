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
	/// ShadowsComponentState, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous | ValueType in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IShadowsComponentState
	{
		/// <summary>
		/// The type of ShadowsComponentState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// ushort: 'UInt16' from Beyond, Kingston, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// byte: 'UInt8' from Casablanca, Roboto.<br/>
		/// uint: 'UInt32' from Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(ushort, byte, uint);

		/// <summary>
		/// The type of ShadowsComponentState.FieldFlagOverride0, which differs between games.
		/// </summary>
		/// <remarks>
		/// ushort: 'UInt16' from Beyond, Kingston, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// byte: 'UInt8' from Casablanca, Roboto.<br/>
		/// uint: 'UInt32' from Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26.<br/>
		/// </remarks>
		public union FieldFlagOverride0Union(ushort, byte, uint);

		/// <summary>
		/// The type of ShadowsComponentState.FieldFlagChanged1, which differs between games.
		/// </summary>
		/// <remarks>
		/// byte: 'UInt8' from FC25, FC26.<br/>
		/// ushort: 'UInt16' from Madden25, Madden26.<br/>
		/// </remarks>
		public union FieldFlagChanged1Union(byte, ushort);

		/// <remarks>
		/// SunShadowmapCascadeSplitDistance1: 'QualityScalableFloat' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Low: 1.0, Medium: 1.0, High: 1.0, Ultra: 1.0 } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IQualityScalableFloat SunShadowmapCascadeSplitDistance1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapViewDistance: 'QualityScalableFloat' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0, Cinematic: -1.0 } in Casablanca, Walrus.<br/>
		/// </remarks>
		IQualityScalableFloat SunShadowmapViewDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapSliceCount: 'QualityScalableInt' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Low: 0, Medium: 0, High: 0, Ultra: 0 } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IQualityScalableInt SunShadowmapSliceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapBackgroundDistance: 'QualityScalableFloat' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IQualityScalableFloat SunShadowmapBackgroundDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascadeSplitDistance3: 'QualityScalableFloat' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Low: 3.0, Medium: 3.0, High: 3.0, Ultra: 3.0 } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IQualityScalableFloat SunShadowmapCascadeSplitDistance3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascadeSplitDistance2: 'QualityScalableFloat' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Low: 2.0, Medium: 2.0, High: 2.0, Ultra: 2.0 } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IQualityScalableFloat SunShadowmapCascadeSplitDistance2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapExtrusionLength: 'Float32' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -1.0 in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float SunShadowmapExtrusionLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowmapAutoExtrusionHeight: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float ShadowmapAutoExtrusionHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapSliceSchemeWeight: 'Float32' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -1.0 in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float SunShadowmapSliceSchemeWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapFirstSliceExtrusionLength: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -1.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float SunShadowmapFirstSliceExtrusionLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapFirstSliceScale: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -1.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float SunShadowmapFirstSliceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in Beyond, Kingston, Morrison, PVZGW3, Talladega, Walrus, 'UInt8' in Casablanca, Roboto, 'UInt32' in Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagOverride0: 'UInt16' in Beyond, Kingston, Morrison, PVZGW3, Talladega, Walrus, 'UInt8' in Casablanca, Roboto, 'UInt32' in Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		FieldFlagOverride0Union FieldFlagOverride0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascadeSplitDistanceEnable: 'QualityScalableBool' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IQualityScalableBool SunShadowmapCascadeSplitDistanceEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CascadeRenderDynamicOnly: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool CascadeRenderDynamicOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowmapAutoExtrusion: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool ShadowmapAutoExtrusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefSunShadowmapViewDistance: 'Float32' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: -1.0 in Casablanca, Walrus.<br/>
		/// </remarks>
		float DefSunShadowmapViewDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5dd300c3: 'QualityScalableFloat' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: 3.0, Medium: 3.0, High: 3.0, Ultra: 3.0 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0x5dd300c3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdc8a8031: 'QualityScalableInt' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableInt _field_0xdc8a8031
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4d6e0e5a: 'QualityScalableFloat' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0x4d6e0e5a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc8e54cbe: 'QualityScalableFloat' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0xc8e54cbe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa7f831ce: 'QualityScalableFloat' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: -10.0, Medium: -10.0, High: -10.0, Ultra: -10.0 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0xa7f831ce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdd1ae3b3: 'QualityScalableFloat' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: 2.0, Medium: 2.0, High: 2.0, Ultra: 2.0 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0xdd1ae3b3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9ad8d3f1: 'QualityScalableFloat' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0x9ad8d3f1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0b30a0b4: 'QualityScalableInt' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableInt _field_0x0b30a0b4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4a9554f4: 'QualityScalableFloat' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0x4a9554f4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfdbe306a: 'QualityScalableInt' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableInt _field_0xfdbe306a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xba12169d: 'QualityScalableFloat' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0xba12169d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf05241ed: 'QualityScalableFloat' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: 1.0, Medium: 1.0, High: 1.0, Ultra: 1.0 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0xf05241ed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6403adc5: 'QualityScalableFloat' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0x6403adc5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x05cca360: 'QualityScalableFloat' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: -2.5, Medium: -2.5, High: -2.5, Ultra: -2.5 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0x05cca360
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb702e123: 'QualityScalableInt' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableInt _field_0xb702e123
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xad416116: 'QualityScalableInt' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: 0, Medium: 0, High: 0, Ultra: 0 } in Dingo.<br/>
		/// </remarks>
		IQualityScalableInt _field_0xad416116
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4347e48c: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x4347e48c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe49b0688: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xe49b0688
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2c83bd7d: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x2c83bd7d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6523441c: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x6523441c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1d8c3b9d: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x1d8c3b9d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x249ead1e: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x249ead1e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7cf401df: 'QualityScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Dingo.<br/>
		/// </remarks>
		IQualityScalableBool _field_0x7cf401df
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb3c12845: 'QualityScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Dingo.<br/>
		/// </remarks>
		IQualityScalableBool _field_0xb3c12845
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc6f01543: 'QualityScalableBool' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Dingo.<br/>
		/// </remarks>
		IQualityScalableBool _field_0xc6f01543
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLocalLightShadowCount: 'QualityScalableInt' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IQualityScalableInt MaxLocalLightShadowCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLightShadowAtlasSlotCountOverride: 'QualityScalableInt' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IQualityScalableInt LocalLightShadowAtlasSlotCountOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLocalLightDynamicShadowCount: 'QualityScalableInt' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IQualityScalableInt MaxLocalLightDynamicShadowCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb49a9a04: 'QualityScalableInt' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IQualityScalableInt _field_0xb49a9a04
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLightStaticMobilityScreenArea: 'Float32' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.0 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float LocalLightStaticMobilityScreenArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowDepthBiasValue: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1000.0 in Excalibur.<br/>
		/// </remarks>
		float SunShadowDepthBiasValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalShadowDepthBiasSlopeScale: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 4.0 in Excalibur.<br/>
		/// </remarks>
		float LocalShadowDepthBiasSlopeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalShadowDepthBiasValue: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 10.0 in Excalibur.<br/>
		/// </remarks>
		float LocalShadowDepthBiasValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowDepthBiasSlopeScale: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 4.0 in Excalibur.<br/>
		/// </remarks>
		float SunShadowDepthBiasSlopeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowSunRotationY: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 60.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float ShadowSunRotationY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowSunRotationX: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float ShadowSunRotationX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowCascadeSplitDistance4: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 4.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float ShadowCascadeSplitDistance4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowCascadeSplitDistance3: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 3.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float ShadowCascadeSplitDistance3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowCascadeSplitDistance1: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float ShadowCascadeSplitDistance1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbeSpecularScale: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float ProbeSpecularScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterCascadesUniformWeightBlendDistance: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: -1.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float CenterCascadesUniformWeightBlendDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbeShadowsNdotLWrapValue: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float ProbeShadowsNdotLWrapValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowCascadeSplitDistance2: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 2.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float ShadowCascadeSplitDistance2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbeIndirectDiffuseScale: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float ProbeIndirectDiffuseScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbeShadowsVisibility: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float ProbeShadowsVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrowdShadowsEnabledOverride: 'BoolOverride' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		BoolOverride CrowdShadowsEnabledOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbeDirectDiffuseScale: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float ProbeDirectDiffuseScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: true in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagOverride1: 'UInt8' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		byte FieldFlagOverride1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged1: 'UInt8' in FC25, FC26, 'UInt16' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		FieldFlagChanged1Union FieldFlagChanged1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RectilinearWarpEnable: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool RectilinearWarpEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSunForFirstShadowLight: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool UseSunForFirstShadowLight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseShortSlopeBias: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool UseShortSlopeBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowSunRotationEnable: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool ShadowSunRotationEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomShadowSplitDistanceEnable: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool CustomShadowSplitDistanceEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterCascadesAroundPhysicalCameraTarget: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool CenterCascadesAroundPhysicalCameraTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AtlasShadowmapsEnable: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: true in FC26.<br/>
		/// </remarks>
		bool AtlasShadowmapsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x66972c39: 'QualityScalableInt' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Glacier.<br/>
		/// </remarks>
		IQualityScalableInt _field_0x66972c39
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascade0Distance: 'QualityScalableFloat' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Incom.<br/>
		/// </remarks>
		IQualityScalableFloat SunShadowmapCascade0Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascade1Distance: 'QualityScalableFloat' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Incom.<br/>
		/// </remarks>
		IQualityScalableFloat SunShadowmapCascade1Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascade2Distance: 'QualityScalableFloat' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Incom.<br/>
		/// </remarks>
		IQualityScalableFloat SunShadowmapCascade2Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascade3Distance: 'QualityScalableFloat' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Incom.<br/>
		/// </remarks>
		IQualityScalableFloat SunShadowmapCascade3Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascade4Distance: 'QualityScalableFloat' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Incom.<br/>
		/// </remarks>
		IQualityScalableFloat SunShadowmapCascade4Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascade5Distance: 'QualityScalableFloat' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in Incom.<br/>
		/// </remarks>
		IQualityScalableFloat SunShadowmapCascade5Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContactShadowLength: 'QualityScalableFloat' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: 0.05, Medium: 0.05, High: 0.05, Ultra: 0.05 } in Incom.<br/>
		/// </remarks>
		IQualityScalableFloat ContactShadowLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapExtraCullLength: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: -1.0 in Incom.<br/>
		/// </remarks>
		float SunShadowmapExtraCullLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapFirstSliceDistance: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: -1.0 in Incom.<br/>
		/// </remarks>
		float SunShadowmapFirstSliceDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascade0Quantize: 'QualityScalableBool' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Incom.<br/>
		/// </remarks>
		IQualityScalableBool SunShadowmapCascade0Quantize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascade1Quantize: 'QualityScalableBool' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Incom.<br/>
		/// </remarks>
		IQualityScalableBool SunShadowmapCascade1Quantize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascade2Quantize: 'QualityScalableBool' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Incom.<br/>
		/// </remarks>
		IQualityScalableBool SunShadowmapCascade2Quantize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascade3Quantize: 'QualityScalableBool' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Incom.<br/>
		/// </remarks>
		IQualityScalableBool SunShadowmapCascade3Quantize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascade4Quantize: 'QualityScalableBool' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Incom.<br/>
		/// </remarks>
		IQualityScalableBool SunShadowmapCascade4Quantize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapCascade5Quantize: 'QualityScalableBool' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Incom.<br/>
		/// </remarks>
		IQualityScalableBool SunShadowmapCascade5Quantize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenSpaceContactShadowsEnable: 'QualityScalableBool' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Incom.<br/>
		/// </remarks>
		IQualityScalableBool ScreenSpaceContactShadowsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransparencyShadowmapsEnable: 'QualityScalableBool' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: false, Medium: false, High: true, Ultra: true } in Incom.<br/>
		/// </remarks>
		IQualityScalableBool TransparencyShadowmapsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmoothTransitionToDistantShadows: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool SmoothTransitionToDistantShadows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyRenderCockpitShadows: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool OnlyRenderCockpitShadows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapExplicitCascadesEnable: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool SunShadowmapExplicitCascadesEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowTargetPosition: 'Vec3' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec3 ShadowTargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowBoxExtents: 'Vec3' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec3 ShadowBoxExtents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoissonDiskRadius: 'Vec4' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 2.0, y: 2.0, z: 2.0, w: 2.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec4 PoissonDiskRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapFarExtrusionLength: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float SunShadowmapFarExtrusionLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomCascadeCount: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		int CustomCascadeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShadowBoxEnable: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool ShadowBoxEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomCascadePositioningEnable: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool CustomCascadePositioningEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cascade2: 'QualityScalableFloat' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in PVZGW3.<br/>
		/// </remarks>
		IQualityScalableFloat Cascade2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cascade3: 'QualityScalableFloat' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in PVZGW3.<br/>
		/// </remarks>
		IQualityScalableFloat Cascade3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cascade0: 'QualityScalableFloat' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in PVZGW3.<br/>
		/// </remarks>
		IQualityScalableFloat Cascade0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cascade1: 'QualityScalableFloat' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in PVZGW3.<br/>
		/// </remarks>
		IQualityScalableFloat Cascade1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapExplicitDistancesExtrusionLength: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		float SunShadowmapExplicitDistancesExtrusionLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplicitlySpecifyCascadeDistances: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool ExplicitlySpecifyCascadeDistances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapSliceCountOffset: 'QualityScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Low: 0, Medium: 0, High: 0, Ultra: 0, Cinematic: 0 } in Walrus.<br/>
		/// </remarks>
		IQualityScalableInt SunShadowmapSliceCountOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapSliceCountMin: 'QualityScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Low: 0, Medium: 0, High: 0, Ultra: 0, Cinematic: 0 } in Walrus.<br/>
		/// </remarks>
		IQualityScalableInt SunShadowmapSliceCountMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapSliceCountMax: 'QualityScalableInt' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1, Cinematic: -1 } in Walrus.<br/>
		/// </remarks>
		IQualityScalableInt SunShadowmapSliceCountMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SunShadowmapSliceResolutionScale: 'QualityScalableFloat' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0, Cinematic: -1.0 } in Walrus.<br/>
		/// </remarks>
		IQualityScalableFloat SunShadowmapSliceResolutionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
