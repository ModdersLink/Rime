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
	/// StepLogicSamplerNodeData, declared in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
	/// </remarks>
	public interface IStepLogicSamplerNodeData :
		IAudioGraphNodeData
	{
		/// <summary>
		/// The type of StepLogicSamplerNodeData.PitchSource, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioGraphNodeData?: 'AudioGraphNodeData' from Beyond, Morrison.<br/>
		/// IOutputNodeData?: 'OutputNodeData' from Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		public union PitchSourceUnion(IAudioGraphNodeData?, IOutputNodeData?);

		/// <remarks>
		/// SamplerNodeDebug: 'StepLogicSamplerNodeDebugData' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IStepLogicSamplerNodeDebugData? SamplerNodeDebug
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSource: 'AudioGraphNodeData' in Beyond, Morrison, 'OutputNodeData' in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		PitchSourceUnion PitchSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchCurve: 'FloatCurve' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		IFloatCurve? PitchCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugins: 'StepLogicSamplerPlugins[]' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IList<IStepLogicSamplerPlugins> Plugins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Wave: 'SoundWaveAssetBase' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		ISoundWaveAssetBase? Wave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmplitudeCurve: 'FloatCurve' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		IFloatCurve? AmplitudeCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'AudioGraphNodePort' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Output: 'AudioGraphNodePort' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPitch: 'AudioGraphNodePort' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort MaxPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'AudioGraphNodePort' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPitch: 'AudioGraphNodePort' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort MinPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Delay: 'AudioGraphNodePort' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort Delay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Release: 'AudioGraphNodePort' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Release
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalWave: 'AudioGraphNodePort' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort ExternalWave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Finished: 'AudioGraphNodePort' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Finished
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinAmplitude: 'AudioGraphNodePort' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort MinAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RateOfFire: 'AudioGraphNodePort' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: { UnconnectedValue: 300.0, ValueIndex: 0, IsConnected: false } in Beyond, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort RateOfFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAmplitude: 'AudioGraphNodePort' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort MaxAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amplitude: 'AudioGraphNodePort' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Beyond, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Trigger: 'AudioGraphNodePort' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable in Beyond, Morrison, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		IAudioGraphNodePort Trigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeType: 'GainFaderFadeType' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 0 in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		GainFaderFadeType FadeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumRateOfFire: 'Float32' in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// Default: 300.0 in Beyond, Casablanca, Incom, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float MaximumRateOfFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetMode: 'SamplerOffsetMode' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, PVZGW3.<br/>
		/// Default: 0 in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		SamplerOffsetMode OffsetMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstantRelease: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool InstantRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Selection: 'AudioGraphNodePort' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort Selection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
