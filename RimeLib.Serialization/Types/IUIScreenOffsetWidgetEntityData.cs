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
	/// UIScreenOffsetWidgetEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIScreenOffsetWidgetEntityData :
		IUIWidgetEntityData
	{
		/// <remarks>
		/// ScreenOffset: 'Vec2' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: 0.0, y: 0.0 } in DAI.<br/>
		/// </remarks>
		IVec2 ScreenOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
