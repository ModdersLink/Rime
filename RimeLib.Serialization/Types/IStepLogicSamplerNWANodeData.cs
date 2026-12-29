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
	/// StepLogicSamplerNWANodeData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IStepLogicSamplerNWANodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Plugins: 'StepLogicSamplerNWAPlugins[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IStepLogicSamplerNWAPlugins> Plugins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SamplerNodeDebug: 'StepLogicSamplerNWANodeDebugData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IStepLogicSamplerNWANodeDebugData? SamplerNodeDebug
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Wave: 'NewWaveAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		INewWaveAsset? Wave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSource: 'AudioGraphNodeData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodeData? PitchSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalWave: 'AudioGraphNodePort' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort ExternalWave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amplitude: 'AudioGraphNodePort' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Finished: 'AudioGraphNodePort' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Finished
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Trigger: 'AudioGraphNodePort' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Trigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Selection: 'AudioGraphNodePort' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Selection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'AudioGraphNodePort' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Release: 'AudioGraphNodePort' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Release
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RateOfFire: 'AudioGraphNodePort' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 300.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort RateOfFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Output: 'AudioGraphNodePort' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumRateOfFire: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 300.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float MaximumRateOfFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeType: 'GainFaderNodeFadeType' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		GainFaderNodeFadeType FadeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstantRelease: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool InstantRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
