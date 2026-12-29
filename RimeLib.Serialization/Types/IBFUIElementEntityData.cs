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
	/// BFUIElementEntityData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IBFUIElementEntityData :
		IRimeElementBaseData,
		IUIElementEntityData
	{
		/// <remarks>
		/// CustomLayout: 'BFUICustomLayout' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska.<br/>
		/// Default: { SnapSettings: { Left: 0, Right: 0, Top: 0, Bottom: 0 }, OverrideDefaultLayout: false } in Tunguska.<br/>
		/// </remarks>
		IBFUICustomLayout CustomLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeFromLayoutContainer: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// </remarks>
		bool ExcludeFromLayoutContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
