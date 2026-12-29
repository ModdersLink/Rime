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
	/// EcsMobileGestureSettings, declared in Dingo, Dingo_1.0.32.5, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26.<br/>
	/// </remarks>
	public interface IEcsMobileGestureSettings :
		ISystemSettings
	{
		/// <remarks>
		/// PanSettings: 'GesturePanSettings' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { PanAxis: 2, PanThreshold: 0.0, SupportsMultitouch: false } in Dingo, FC26, { PanThreshold: 0.0, PanAxis: 2, SupportsMultitouch: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IGesturePanSettings PanSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwipeSettings: 'GestureSwipeSettings' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { SwipeAxis: 2, SwipeThreshold: 0.0, SwipeVelocity: 1.0 } in Dingo, { SwipeThreshold: 0.0, SwipeAxis: 2, SwipeVelocity: 1.0 } in Dingo_1.0.32.5, { SwipeVelocity: 1.0, SwipeAxis: 2, SwipeThreshold: 0.0 } in FC26.<br/>
		/// </remarks>
		IGestureSwipeSettings SwipeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TapSettings: 'GestureTapSettings' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { TapCount: 1, TapThreshold: 0.3 } in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IGestureTapSettings TapSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PinchAndRotateSettings: 'GesturePinchAndRotateSettings' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { PinchThreshold: 0.0, RotateThreshold: 0.0 } in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IGesturePinchAndRotateSettings PinchAndRotateSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LongPressSettings: 'GestureLongPressSettings' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: { HeldDuration: 0.5 } in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IGestureLongPressSettings LongPressSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
