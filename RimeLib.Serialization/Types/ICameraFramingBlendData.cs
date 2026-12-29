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
	/// CameraFramingBlendData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ICameraFramingBlendData :
		I_type_0x8dbb3f30
	{
		/// <summary>
		/// The type of CameraFramingBlendData.YawSlices, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xb2501b11&gt;: '_type_0xb2501b11[]' from Dingo.<br/>
		/// IList&lt;I_type_0xce6c0093&gt;: '_type_0xce6c0093[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union YawSlicesUnion(IList<I_type_0xb2501b11>, IList<I_type_0xce6c0093>);

		/// <remarks>
		/// _field_0x69ae215d: 'DynamicCameraFloat' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Dingo.<br/>
		/// </remarks>
		IDynamicCameraFloat _field_0x69ae215d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcc77df39: 'DynamicCameraFloat' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Dingo.<br/>
		/// </remarks>
		IDynamicCameraFloat _field_0xcc77df39
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x73b66699: 'DynamicCameraFloat' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Dingo.<br/>
		/// </remarks>
		IDynamicCameraFloat _field_0x73b66699
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa2818d02: 'FramingCameraControllerData[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IFramingCameraControllerData?> _field_0xa2818d02
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc0b983d0: 'Vec3' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec3 _field_0xc0b983d0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawSlices: '_type_0xb2501b11[]' in Dingo, '_type_0xce6c0093[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		YawSlicesUnion YawSlices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x26f62588: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 75.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x26f62588
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb7930f7a: 'FramingSetPitchMode' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1 in Dingo.<br/>
		/// </remarks>
		FramingSetPitchMode _field_0xb7930f7a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9e0f301d: 'FramingSetYawMode' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		FramingSetYawMode _field_0x9e0f301d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc958325c: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -75.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xc958325c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3ad8ced8: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 90.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x3ad8ced8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x31975e7c: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: -90.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x31975e7c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5a4f7c78: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x5a4f7c78
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalScale: 'DynamicCameraFloat' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDynamicCameraFloat GlobalScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirroredFactor: 'DynamicCameraFloat' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDynamicCameraFloat MirroredFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfde4bc7e: 'DynamicCameraFloat' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDynamicCameraFloat _field_0xfde4bc7e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdba4f6c9: 'FramingCameraControllerData[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IFramingCameraControllerData?> _field_0xdba4f6c9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x60dbcc1f: 'Vec3' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec3 _field_0x60dbcc1f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumPitch: 'Float32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 75.0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		float MaximumPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumYaw: 'Float32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 90.0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		float MaximumYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7ce5ae1a: 'FramingSetYawMode' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		FramingSetYawMode _field_0x7ce5ae1a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumPitch: 'Float32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: -75.0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		float MinimumPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumYaw: 'Float32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: -90.0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		float MinimumYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4a01149e: 'FramingSetPitchMode' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 1 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		FramingSetPitchMode _field_0x4a01149e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe161101f: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0xe161101f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
