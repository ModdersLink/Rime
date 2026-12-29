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
	/// CharacterVRCollisionCinebitBehaviorData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ICharacterVRCollisionCinebitBehaviorData :
		IVRCollisionCinebitBehaviorData
	{
		/// <remarks>
		/// EyeOffset: 'Vec3' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { x: 0.0, y: 1.6285, z: 0.12 } in Incom.<br/>
		/// </remarks>
		IVec3 EyeOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeBufferZoneSize: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.05 in Incom.<br/>
		/// </remarks>
		float FadeBufferZoneSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
