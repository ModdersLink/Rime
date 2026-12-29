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
	/// LowLodOffset, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Tunguska.<br/>
	/// </remarks>
	public interface ILowLodOffset
	{
		/// <remarks>
		/// Offset: 'LinearTransform' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Tunguska.<br/>
		/// </remarks>
		ILinearTransform Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pose: 'CharacterPoseType' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		CharacterPoseType Pose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
