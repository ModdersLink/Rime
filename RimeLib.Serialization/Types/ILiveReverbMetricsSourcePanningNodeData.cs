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
	/// LiveReverbMetricsSourcePanningNodeData, declared in Dingo, Dingo_1.0.32.5, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
	/// </remarks>
	public interface ILiveReverbMetricsSourcePanningNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// In: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanSize: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2.0 in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// </remarks>
		float PanSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BleedMaxDistance: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 3.5 in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// </remarks>
		float BleedMaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumBleed: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// </remarks>
		float MaximumBleed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BleedMinDistance: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2.5 in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// </remarks>
		float BleedMinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegacyPanningMode: 'LiveReverbMetricsLegacyPanningMode' in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// </remarks>
		LiveReverbMetricsLegacyPanningMode LegacyPanningMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanningMode: 'LiveReverbMetricsSourcePanningMode' in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// </remarks>
		LiveReverbMetricsSourcePanningMode PanningMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanPlugin: 'SoundGraphPluginRef' in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Morrison.<br/>
		/// Default: { IsValid: false, _field_0x2b32ff5e: 0, _field_0x5b83ecb2: 0 } in Dingo, { VoiceIndex: 0, IsValid: false, PluginIndex: 0 } in Dingo_1.0.32.5, { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Glacier, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison.<br/>
		/// </remarks>
		ISoundGraphPluginRef PanPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
