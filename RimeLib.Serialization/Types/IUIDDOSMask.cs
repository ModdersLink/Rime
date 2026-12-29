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
	/// UIDDOSMask, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Havana.<br/>
	/// </remarks>
	public interface IUIDDOSMask
	{
		/// <remarks>
		/// DistortionParams: 'UIDDOSDistortionParams' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { MinScale: { x: 0.0, y: 0.0 }, MaxScale: { x: 0.0, y: 0.0 }, MinOffset: { x: 0.0, y: 0.0 }, MaxOffset: { x: 0.0, y: 0.0 }, MinAlpha: 0.0, MaxAlpha: 0.0 } in Havana.<br/>
		/// </remarks>
		IUIDDOSDistortionParams DistortionParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rect: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Havana.<br/>
		/// </remarks>
		IVec2 Rect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
