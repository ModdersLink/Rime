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
	/// PVZUICommanderScreenData, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZUICommanderScreenData :
		IPVZUICppScreenData
	{
		/// <remarks>
		/// MapFocusMargins: 'Vec4' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IVec4 MapFocusMargins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualWidgetType: 'UIVisualWidgetType' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		UIVisualWidgetType VisualWidgetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
