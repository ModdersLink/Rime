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
	/// GrainPlayerNodeData, declared in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IGrainPlayerNodeData :
		IAudioGraphNodeData
	{
		/// <summary>
		/// The type of GrainPlayerNodeData.Wave, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundWaveAsset?: 'SoundWaveAsset' from Contact, PVZGW2.<br/>
		/// INewWaveAsset?: 'NewWaveAsset' from Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		public union WaveUnion(ISoundWaveAsset?, INewWaveAsset?);

		/// <summary>
		/// The type of GrainPlayerNodeData.PitchSource, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioGraphNodeData?: 'AudioGraphNodeData' from Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// IOutputNodeData?: 'OutputNodeData' from PVZGW2.<br/>
		/// </remarks>
		public union PitchSourceUnion(IAudioGraphNodeData?, IOutputNodeData?);

		/// <remarks>
		/// MaxGrainCount: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1 in Contact.<br/>
		/// </remarks>
		int MaxGrainCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Trigger: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Trigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stop: 'AudioGraphNodePort' in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort Stop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amplitude: 'AudioGraphNodePort' in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'AudioGraphNodePort' in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Wave: 'SoundWaveAsset' in Contact, PVZGW2, 'NewWaveAsset' in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		WaveUnion Wave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_Variation: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_Variation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_StartPosition: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_StartPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_StartPositionMinRandom: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_StartPositionMinRandom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_StartPositionMaxRandom: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_StartPositionMaxRandom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_Size: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_Size
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_SizeMinRandom: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_SizeMinRandom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_SizeMaxRandom: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_SizeMaxRandom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_Amplitude: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_Amplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_AmplitudeMinRandom: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_AmplitudeMinRandom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_AmplitudeMaxRandom: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_AmplitudeMaxRandom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_AmplitudeAttack: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_AmplitudeAttack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_AmplitudeDecay: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_AmplitudeDecay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_AmplitudeSustain: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_AmplitudeSustain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_AmplitudeRelease: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_AmplitudeRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_Pitch: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_PitchMinRandom: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_PitchMinRandom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_PitchMaxRandom: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_PitchMaxRandom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_PitchAttack: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_PitchAttack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_PitchDecay: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_PitchDecay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_PitchSustain: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_PitchSustain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grain_PitchRelease: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort Grain_PitchRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Output: 'AudioGraphNodePort' in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveGrainCount: 'AudioGraphNodePort' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact.<br/>
		/// </remarks>
		IAudioGraphNodePort ActiveGrainCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Voices: 'GrainPlayerVoicePlugins[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IGrainPlayerVoicePlugins> Voices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Looping: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool Looping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldStopPreviousGrains: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool ShouldStopPreviousGrains
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSource: 'AudioGraphNodeData' in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW3, Roboto, Talladega, 'OutputNodeData' in PVZGW2.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		PitchSourceUnion PitchSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugins: 'GrainPlayerPlugins[]' in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IGrainPlayerPlugins> Plugins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrossFadeLength: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort CrossFadeLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4849e122: 'AudioGraphNodePort' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo.<br/>
		/// </remarks>
		IAudioGraphNodePort _field_0x4849e122
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Start: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort Start
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Position: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Selection: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, PVZGW3, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Talladega, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, PVZGW3, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort Selection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindowSize: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort WindowSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x37814493: 'AudioGraphNodePort' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo.<br/>
		/// </remarks>
		IAudioGraphNodePort _field_0x37814493
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalWave: 'AudioGraphNodePort' in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort ExternalWave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowableDrift: 'AudioGraphNodePort' in Dingo_1.0.32.5, Talladega.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Talladega.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo_1.0.32.5, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort AllowableDrift
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrainSize: 'AudioGraphNodePort' in Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Dingo_1.0.32.5, Excalibur, Morrison, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IAudioGraphNodePort GrainSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
