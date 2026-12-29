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
	/// UITransitionEffectAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUITransitionEffectAsset :
		IAsset
	{
		/// <remarks>
		/// LoadingEffectData: 'UITransitionEffectData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { AnimatedTexture: null, HorizontalOffset: 0, VerticalOffset: 0, HorizontalAlign: 1, VerticalAlign: 1, FadeSpeedSec: 1.0, MinimumDisplayTimeSec: 3.0, BlackScreenDelay: 4.0 } in DAI.<br/>
		/// </remarks>
		IUITransitionEffectData LoadingEffectData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SavingEffectData: 'UITransitionEffectData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { AnimatedTexture: null, HorizontalOffset: 0, VerticalOffset: 0, HorizontalAlign: 1, VerticalAlign: 1, FadeSpeedSec: 1.0, MinimumDisplayTimeSec: 3.0, BlackScreenDelay: 4.0 } in DAI.<br/>
		/// </remarks>
		IUITransitionEffectData SavingEffectData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackScreenCutoffPercent: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float BlackScreenCutoffPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StageWidth: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1920 in DAI.<br/>
		/// </remarks>
		int StageWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StageHeight: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1080 in DAI.<br/>
		/// </remarks>
		int StageHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
