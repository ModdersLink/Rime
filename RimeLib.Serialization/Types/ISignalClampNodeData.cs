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
	/// SignalClampNodeData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISignalClampNodeData :
		IRmsSignalNodeData
	{
		/// <remarks>
		/// SignalThreshold: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float SignalThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeDebugName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "Unknown" in Contact.<br/>
		/// </remarks>
		string NodeDebugName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gain: 'SoundGraphPluginRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Contact.<br/>
		/// </remarks>
		ISoundGraphPluginRef Gain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
