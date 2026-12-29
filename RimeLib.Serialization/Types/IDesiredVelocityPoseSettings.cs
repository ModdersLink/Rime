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
	/// DesiredVelocityPoseSettings, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IDesiredVelocityPoseSettings
	{
		/// <remarks>
		/// ThrottleModifierCurve: 'Vec2[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IVec2> ThrottleModifierCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pose: 'FBCharacterPoseType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 475999738 in PVZGW3.<br/>
		/// </remarks>
		FBCharacterPoseType Pose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
