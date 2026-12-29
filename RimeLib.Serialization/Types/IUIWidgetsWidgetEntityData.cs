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
	/// UIWidgetsWidgetEntityData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IUIWidgetsWidgetEntityData :
		IUIWidgetEntityData,
		IRimeWidgetEntityData
	{
		/// <remarks>
		/// MouseBehaviorData: 'UIWidgetsMouseBehaviorDataBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IUIWidgetsMouseBehaviorDataBase? MouseBehaviorData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomMuteTime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float CustomMuteTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AudioBehavior: 'UIWidgetsWidgetAudioBehavior' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2 in Morrison.<br/>
		/// </remarks>
		UIWidgetsWidgetAudioBehavior AudioBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
