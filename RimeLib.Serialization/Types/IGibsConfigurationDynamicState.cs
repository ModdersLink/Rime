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
	/// GibsConfigurationDynamicState, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IGibsConfigurationDynamicState
	{
		/// <summary>
		/// The type of GibsConfigurationDynamicState.ClipmapLevelCount, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from Madden25, Madden26.<br/>
		/// </remarks>
		public union ClipmapLevelCountUnion(uint, IQualityScalableInt);

		/// <summary>
		/// The type of GibsConfigurationDynamicState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Dingo, Dingo_1.0.32.5.<br/>
		/// ushort: 'UInt16' from FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(uint, ushort);

		/// <remarks>
		/// _field_0x4b0efbfc: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x4b0efbfc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbc4b64ec: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0xbc4b64ec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfeb649aa: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0xfeb649aa
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7ee7ad10: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0x7ee7ad10
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GridResolution: 'Vec3' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in Madden25.<br/>
		/// Default: { x: 8.0, y: 8.0, z: 8.0 } in Dingo, FC26, Madden25, Madden26, { X: 8.0, Y: 8.0, Z: 8.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 GridResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xaf0e9190: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0xaf0e9190
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa0fc8304: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xa0fc8304
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipmapLevelCount: 'UInt32' in Dingo, Dingo_1.0.32.5, FC26, Glacier, 'QualityScalableInt' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: 3 in Dingo, Dingo_1.0.32.5, FC26, Glacier, { Low: 3, Medium: 3, High: 3, Ultra: 3 } in Madden25, Madden26.<br/>
		/// </remarks>
		ClipmapLevelCountUnion ClipmapLevelCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbeGridSizeMode: 'GibsProbeVolumeSizeMode' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		GibsProbeVolumeSizeMode ProbeGridSizeMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcbae4987: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0xcbae4987
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc69b3faf: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 4 in Dingo.<br/>
		/// </remarks>
		uint _field_0xc69b3faf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x20e16177: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x20e16177
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6869237a: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 10 in Dingo.<br/>
		/// </remarks>
		uint _field_0x6869237a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1c49b8e7: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x1c49b8e7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GridPositionMode: 'GibsVolumePositionMode' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		GibsVolumePositionMode GridPositionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfelGiState: 'GibsExecutionState' in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// </remarks>
		GibsExecutionState SurfelGiState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt32' in Dingo, Dingo_1.0.32.5, 'UInt16' in FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SolveOffscreenSurfels: 'Boolean' in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// </remarks>
		bool SolveOffscreenSurfels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldBoundsExtents: 'Vec3' in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in Madden25.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, { x: 0.0, y: 0.0, z: 0.0 } in FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IVec3 WorldBoundsExtents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinestCellSize: 'Vec3' in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in Madden25.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Dingo_1.0.32.5, Glacier, { x: 1.0, y: 1.0, z: 1.0 } in FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IVec3 FinestCellSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplicitGridPosition: 'Vec3' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, { x: 0.0, y: 0.0, z: 0.0 } in FC26.<br/>
		/// </remarks>
		IVec3 ExplicitGridPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldBoundsOrigin: 'Vec3' in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in Madden25.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, { x: 0.0, y: 0.0, z: 0.0 } in FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IVec3 WorldBoundsOrigin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbb041d36: 'Vec3' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec3 _field_0xbb041d36
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipmapSliceCount: 'UInt32' in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 4 in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		uint ClipmapSliceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetRequestVersion: 'UInt32' in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		uint ResetRequestVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd1ac6953: 'Float32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: -1.0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		float _field_0xd1ac6953
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfelGridScale: 'Float32' in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 1.0 in Dingo_1.0.32.5, FC26, Glacier, 4.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float SurfelGridScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x21462bcd: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 10 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0x21462bcd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftResetRequestVersion: 'UInt32' in Dingo_1.0.32.5, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Madden26.<br/>
		/// Default: 0 in Dingo_1.0.32.5, Madden26.<br/>
		/// </remarks>
		uint SoftResetRequestVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseBoundsFromVolumeEntity: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool UseBoundsFromVolumeEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideBounds: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool OverrideBounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterOnCamera: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool CenterOnCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
