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
	/// RenderLevelDescriptionComponent, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IRenderLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// DynamicResolutionScaleMaxTargetTime: 'PlatformScalableFloat' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Xb1: -1.0, Ios: -1.0, Ps5: -1.0, Default: -1.0, Xbsx: -1.0, Linux: -1.0, Sprout: -1.0, Android: -1.0, Nx: -1.0, Ps4: -1.0, Osx: -1.0 } in Glacier, { Ios: -1.0, Default: -1.0, Stadia: -1.0, Osx: -1.0, Xb1: -1.0, Ps5: -1.0, Xbsx: -1.0, Nx: -1.0, Ps4: -1.0, Android: -1.0, Linux: -1.0 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat DynamicResolutionScaleMaxTargetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresentInterval: 'PlatformScalableInt' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Xb1: -1, Ios: -1, Ps5: -1, Default: -1, Xbsx: -1, Linux: -1, Sprout: -1, Android: -1, Nx: -1, Ps4: -1, Osx: -1 } in Glacier, { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableInt PresentInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicResolutionScaleTargetTime: 'PlatformScalableFloat' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Xb1: -1.0, Ios: -1.0, Ps5: -1.0, Default: -1.0, Xbsx: -1.0, Linux: -1.0, Sprout: -1.0, Android: -1.0, Nx: -1.0, Ps4: -1.0, Osx: -1.0 } in Glacier, { Ios: -1.0, Default: -1.0, Stadia: -1.0, Osx: -1.0, Xb1: -1.0, Ps5: -1.0, Xbsx: -1.0, Nx: -1.0, Ps4: -1.0, Android: -1.0, Linux: -1.0 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableFloat DynamicResolutionScaleTargetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CircularDofEnableHighRes: 'PlatformScalableBool' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Xb1: false, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: false, Osx: true } in Glacier, { Ios: true, Default: true, Stadia: true, Osx: true, Xb1: false, Ps5: true, Xbsx: true, Nx: true, Ps4: false, Android: true, Linux: true } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableBool CircularDofEnableHighRes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
