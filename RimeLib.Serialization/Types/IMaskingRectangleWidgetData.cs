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
	/// MaskingRectangleWidgetData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IMaskingRectangleWidgetData :
		IUIWidgetEntityData
	{
		/// <remarks>
		/// RectangleMask: 'Vec4' in Genesis.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Genesis.<br/>
		/// </remarks>
		IVec4 RectangleMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
