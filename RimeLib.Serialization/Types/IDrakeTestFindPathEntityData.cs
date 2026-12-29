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
	/// DrakeTestFindPathEntityData, declared in Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IDrakeTestFindPathEntityData :
		IEntityData
	{
		/// <remarks>
		/// StartPoint: 'Vec3' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Dingo, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 StartPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickHalfExtents: 'Vec3' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { x: 0.2, y: 1.0, z: 0.2 } in Dingo, { X: 0.2, Y: 1.0, Z: 0.2 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 PickHalfExtents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Endpoint: 'Vec3' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 0.0 } in Dingo, { X: 1.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec3 Endpoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueryParams: 'DrakeQueryParams' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { AreaIdMask: 18446744073709551614, ExcludeFlags: 0, IncludeFlags: 65535, LinkIncludeFlags: 65535, pathSharingPenalty: 0.0, _field_0x846b14a1: false, _field_0x2d2b8d67: true } in Dingo, { AreaIdMask: 18446744073709551614, LinkIncludeFlags: 65535, IncludeFlags: 65535, pathSharingPenalty: 0.0, IncludePolysAndLinksWithNoFlags: true } in Dingo_1.0.32.5, { AreaIdMask: 18446744073709551614, pathSharingPenalty: 0.0, IncludeFlags: 65535, LinkIncludeFlags: 65535, ExcludeFlags: 0, IncludePolysAndLinksWithNoFlags: true, _field_0x251a8cb1: false } in Glacier.<br/>
		/// </remarks>
		IDrakeQueryParams QueryParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaCosts: 'DrakeTest_AreaCost[]' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<IDrakeTest_AreaCost> AreaCosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7dd89026: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 10.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x7dd89026
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavLayerIndex: 'UInt32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		uint NavLayerIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 2 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2786a7b2: 'Float32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 10.0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		float _field_0x2786a7b2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0e9975c7: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 10.0 in Glacier.<br/>
		/// </remarks>
		float _field_0x0e9975c7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
