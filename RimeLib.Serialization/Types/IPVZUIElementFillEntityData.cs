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
	/// PVZUIElementFillEntityData, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZUIElementFillEntityData :
		IUIElementFillEntityData
	{
		/// <remarks>
		/// DynamicSize: 'Vec2' in PVZGW2.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW2.<br/>
		/// Default: { x: 0.0, y: 0.0 } in PVZGW2.<br/>
		/// </remarks>
		IVec2 DynamicSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
