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
	/// DiceWeaponSamplerNodeData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDiceWeaponSamplerNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Wave: 'SoundWaveAssetBase' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ISoundWaveAssetBase? Wave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugins: 'DiceWeaponSamplerPlugins[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IDiceWeaponSamplerPlugins> Plugins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSource: 'AudioGraphNodeData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodeData? PitchSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Release: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Release
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amplitude: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Trigger: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Trigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalWave: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort ExternalWave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Output: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Finished: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Finished
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RateOfFire: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 300.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort RateOfFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Selection: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Selection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeType: 'GainFaderNodeFadeType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		GainFaderNodeFadeType FadeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutPercentage: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.5 in Morrison.<br/>
		/// </remarks>
		float FadeOutPercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TolerateNullSelection: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool TolerateNullSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstantRelease: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool InstantRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
