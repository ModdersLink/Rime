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
	/// TargetLockingBehaviorData_ScreenSpace, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface ITargetLockingBehaviorData_ScreenSpace :
		ITargetLockingBehaviorData_SpatialQuery
	{
		/// <remarks>
		/// AllowedAngles: 'Vec2' in Beyond, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: { x: 30.0, y: 20.0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IVec2 AllowedAngles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
