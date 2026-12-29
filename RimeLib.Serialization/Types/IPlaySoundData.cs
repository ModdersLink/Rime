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
	/// PlaySoundData, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IPlaySoundData
	{
		/// <summary>
		/// The type of PlaySoundData.Sound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Beyond, Glacier.<br/>
		/// ISoundAsset?: 'SoundAsset' from Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union SoundUnion(ILegacyBaseSoundAsset?, ISoundAsset?);

		/// <summary>
		/// The type of PlaySoundData.StartEvent, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioGraphEvent?: 'AudioGraphEvent' from Beyond, Glacier.<br/>
		/// IAudioPatchInterfaceEventParameterData?: 'AudioPatchInterfaceEventParameterData' from Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union StartEventUnion(IAudioGraphEvent?, IAudioPatchInterfaceEventParameterData?);

		/// <remarks>
		/// Position: 'TransformProvider' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		ITransformProvider? Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sound: 'LegacyBaseSoundAsset' in Beyond, Glacier, 'SoundAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		SoundUnion Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartEvent: 'AudioGraphEvent' in Beyond, Glacier, 'AudioPatchInterfaceEventParameterData' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		StartEventUnion StartEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'ActionStateSoundParameter[]' in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<IActionStateSoundParameter?> Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x38ce971c: 'AudioPatchInterfaceValueParameterData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IAudioPatchInterfaceValueParameterData? _field_0x38ce971c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'ActionFunctionTransformDelegate' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ActionFunctionTransformDelegate Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6a8a665a: 'AudioPatchInterfaceValueParameterData' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAudioPatchInterfaceValueParameterData? _field_0x6a8a665a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
