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
	/// UIWidgetSoundMapping, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIWidgetSoundMapping :
		IUISoundMappingBase
	{
		/// <remarks>
		/// WidgetEvent: 'WidgetEventQueryPair' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Name: "", Query: 0, InstanceName: "", IsOutput: true } in DAI.<br/>
		/// </remarks>
		IWidgetEventQueryPair WidgetEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundEvent: 'AudioGraphEvent' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAudioGraphEvent? SoundEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundAction: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? SoundAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
