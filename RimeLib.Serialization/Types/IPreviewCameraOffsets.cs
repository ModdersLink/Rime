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
	/// PreviewCameraOffsets, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in PVZGW1, PVZGW2, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IPreviewCameraOffsets
	{
		/// <remarks>
		/// CharacterSpawnScreenOffset: 'Vec3' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: { x: 0.0, y: -1.5, z: -5.0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IVec3 CharacterSpawnScreenOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterCustomizationScreenOffset: 'Vec3' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: { x: 3.0, y: -0.5, z: -3.0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IVec3 CharacterCustomizationScreenOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team: 'TeamId' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		TeamId Team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
