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
	/// MultiDirectionalDriveConfiguration, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IMultiDirectionalDriveConfiguration
	{
		/// <summary>
		/// The type of MultiDirectionalDriveConfiguration.Constraints, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x8481900f: '_type_0x8481900f' from Dingo.<br/>
		/// I_type_0xa1c2ab49: '_type_0xa1c2ab49' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ConstraintsUnion(I_type_0x8481900f, I_type_0xa1c2ab49);

		/// <remarks>
		/// Constraints: '_type_0x8481900f' in Dingo, '_type_0xa1c2ab49' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0x9ef8ab79: { x: 1.0, y: 0.0, z: 0.0 }, _field_0x9ad85309: { x: 0.0, y: 1.0, z: 0.0 }, _field_0x5fbbb656: { x: 0.0, y: 1.0, z: 0.0 }, _field_0x0057c52f: { x: 1.0, y: 0.0, z: 0.0 }, _field_0xddeb14f0: 0.0, _field_0xbe6ecf99: 0.0, _field_0xe64f8fb0: 0.0, _field_0x884de77b: 0.0, _field_0xb8d5aca6: 0.0, _field_0x86b6f729: 0.0, _field_0x65a38f0e: 0.0, _field_0x75951433: 0.0, _field_0x23d203e8: 0.0, _field_0x7c0c3fea: false, _field_0xfe616d30: false } in Dingo, { _field_0x96485129: { X: 0.0, Y: 1.0, Z: 0.0 }, _field_0x4f962be9: { X: 1.0, Y: 0.0, Z: 0.0 }, _field_0x111ddaec: { X: 1.0, Y: 0.0, Z: 0.0 }, _field_0x78633510: { X: 0.0, Y: 1.0, Z: 0.0 }, _field_0xe1151836: 0.0, _field_0x54288ee5: 0.0, _field_0xbd5ed6de: 0.0, _field_0xe1040ab8: 0.0, _field_0x8191cf06: 0.0, _field_0x6ddbc89a: 0.0, _field_0x882d8eaf: 0.0, _field_0xb1661d2a: 0.0, _field_0x582cbd45: 0.0, _field_0x86c05ba6: false, _field_0xdd8e21cf: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ConstraintsUnion Constraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTransform: 'LinearTransform' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Right: { x: 1.0, y: 0.0, z: 0.0 }, Up: { x: 0.0, y: 1.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Trans: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ILinearTransform TargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalOffset: 'Vec3' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec3 LocalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalOrientation: 'Quat' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in Dingo, { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IQuat LocalOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
