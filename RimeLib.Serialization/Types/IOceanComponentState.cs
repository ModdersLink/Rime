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
	/// OceanComponentState, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IOceanComponentState
	{
		/// <summary>
		/// The type of OceanComponentState.FieldFlagOverride0, which differs between games.
		/// </summary>
		/// <remarks>
		/// ushort: 'UInt16' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// uint: 'UInt32' from Dingo, Glacier.<br/>
		/// </remarks>
		public union FieldFlagOverride0Union(ushort, uint);

		/// <summary>
		/// The type of OceanComponentState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// ushort: 'UInt16' from Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// uint: 'UInt32' from Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(ushort, uint);

		/// <remarks>
		/// SunShadowScale: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.4 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float SunShadowScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterAbsorptionRed: 'Float32' in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.42 in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float WaterAbsorptionRed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IndexOfRefraction: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.03 in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, Talladega, 0.74 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float IndexOfRefraction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterAbsorptionScale: 'Float32' in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float WaterAbsorptionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterAbsorptionBlue: 'Float32' in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.02 in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float WaterAbsorptionBlue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoreFadeDistance: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.5 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float ShoreFadeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslucencyScale: 'Float32' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: 0.3 in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		float TranslucencyScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterAbsorptionGreen: 'Float32' in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.05 in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		float WaterAbsorptionGreen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagOverride0: 'UInt16' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, Talladega, 'UInt32' in Dingo, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		FieldFlagOverride0Union FieldFlagOverride0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, Talladega, 'UInt32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8d3ba18d: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.54, y: 0.51, z: 0.44 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x8d3ba18d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8e66e991: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x8e66e991
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Albedo: 'Vec3' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { x: 0.65, y: 0.95, z: 0.98 } in Dingo, { X: 0.65, Y: 0.95, Z: 0.98 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 Albedo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3dbd9f07: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.3 in Dingo.<br/>
		/// </remarks>
		float _field_0x3dbd9f07
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1c39b482: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.5 in Dingo.<br/>
		/// </remarks>
		float _field_0x1c39b482
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x58b50097: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.2 in Dingo.<br/>
		/// </remarks>
		float _field_0x58b50097
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7290be59: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.1 in Dingo.<br/>
		/// </remarks>
		float _field_0x7290be59
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5703da28: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.4 in Dingo.<br/>
		/// </remarks>
		float _field_0x5703da28
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x00cae13c: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.74 in Dingo.<br/>
		/// </remarks>
		float _field_0x00cae13c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x12e9987e: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.5 in Dingo.<br/>
		/// </remarks>
		float _field_0x12e9987e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0e2325db: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x0e2325db
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc5b48eaf: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xc5b48eaf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3f1826f8: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x3f1826f8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8b3f4273: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x8b3f4273
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3652bdc0: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x3652bdc0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x253c6373: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x253c6373
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeafloorColor: 'Vec3' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { X: 0.54, Y: 0.51, Z: 0.44 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 SeafloorColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamTint: 'Vec3' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 FoamTint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistortionSupressionScale: 'Float32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Kingston, Madden25.<br/>
		/// Default: 0.1 in Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		float DistortionSupressionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamShoreFadeDistance: 'Float32' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.5 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float FoamShoreFadeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamSmoothness: 'Float32' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.2 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float FoamSmoothness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DiffuseScatteringAsymetry: 'Float32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0.3 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float DiffuseScatteringAsymetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceOfAlbedo: 'Float32' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float DistanceOfAlbedo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnderwaterFogEnable: 'Boolean' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool UnderwaterFogEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamEnable: 'Boolean' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool FoamEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimplifiedDistortion: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: true in Dingo_1.0.32.5, Glacier, false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool SimplifiedDistortion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Underwater: 'Boolean' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool Underwater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialModel: 'OceanMaterialModel' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		OceanMaterialModel MaterialModel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7d0c453d: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x7d0c453d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLocalReflections: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool EnableLocalReflections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
