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
	/// UIWidgetsListElementBehavior, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IUIWidgetsListElementBehavior :
		IAsset
	{
		/// <remarks>
		/// AnimTimeCurve: 'AudioCurve' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Points: null, CurveType: 0 } in Contact.<br/>
		/// </remarks>
		IAudioCurve AnimTimeCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animation: 'UIWidgetsInterpolation' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 7 in Contact.<br/>
		/// </remarks>
		UIWidgetsInterpolation Animation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
