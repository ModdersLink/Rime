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
	/// AlternatingSamplerNodeData, declared in Beyond, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAlternatingSamplerNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// PitchSource: 'AudioGraphNodeData' in Beyond, Glacier, Kingston.<br/>
		/// Flags: none in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodeData? PitchSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Wave: 'SoundWaveAssetBase' in Beyond, Glacier, Kingston.<br/>
		/// Flags: none in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		ISoundWaveAssetBase? Wave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugins: 'AlternatingSamplerPlugins[]' in Beyond, Glacier, Kingston.<br/>
		/// Flags: none in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IAlternatingSamplerPlugins> Plugins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Selection: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Selection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalWave: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort ExternalWave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Output: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CooldownTime: 'AudioGraphNodePort' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond.<br/>
		/// </remarks>
		IAudioGraphNodePort CooldownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Release: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Release
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Trigger: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Trigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeInDuration: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort FadeInDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amplitude: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutDuration: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort FadeOutDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Finished: 'AudioGraphNodePort' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Finished
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutType: 'GainFaderNodeFadeType' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		GainFaderNodeFadeType FadeOutType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeInType: 'GainFaderNodeFadeType' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		GainFaderNodeFadeType FadeInType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TolerateNullSelection: 'Boolean' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		bool TolerateNullSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstantRelease: 'Boolean' in Beyond, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Kingston.<br/>
		/// </remarks>
		bool InstantRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SamplerNodeDebug: 'DiceSamplerNodeDebugData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceSamplerNodeDebugData? SamplerNodeDebug
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Segment: 'AudioGraphNodePort' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { UnconnectedValue: -1.0, ValueIndex: 0, IsConnected: false } in Glacier.<br/>
		/// </remarks>
		IAudioGraphNodePort Segment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Delay: 'AudioGraphNodePort' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Glacier.<br/>
		/// </remarks>
		IAudioGraphNodePort Delay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoolDownTime: 'AudioGraphNodePort' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort CoolDownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StepMode: 'SegmentStepMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		SegmentStepMode StepMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoopSegments: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool LoopSegments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysUpdateVoicePortValues: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool AlwaysUpdateVoicePortValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
