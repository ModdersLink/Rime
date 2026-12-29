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
	/// LightFixtureAnimationControllerColorKeyframe, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface ILightFixtureAnimationControllerColorKeyframe :
		ILightFixtureAnimationControllerKeyframe
	{
		/// <remarks>
		/// Value: 'Vec3' in Beyond, Glacier.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Beyond, { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
