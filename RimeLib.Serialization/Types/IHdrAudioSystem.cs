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
	/// HdrAudioSystem, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IHdrAudioSystem :
		IAudioSystem
	{
		/// <remarks>
		/// State: 'HdrSystemState' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { SoundLevel: 0.0, WindowTop: 0.0, SoundLevelAmplitude: 0.0, ScalingLevel: 0.0, Energy: 0.0, WindowBottom: 0.0, EnergyAtPeak: 0.0, IsReleasing: false } in PVZGW3, { ScalingLevel: 0.0, SoundLevel: 0.0, WindowBottom: 0.0, Energy: 0.0, WindowTop: 0.0, EnergyAtPeak: 0.0, SoundLevelAmplitude: 0.0, IsReleasing: false } in Roboto.<br/>
		/// </remarks>
		IHdrSystemState State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Settings: 'HdrSetting' in PVZGW3, Roboto.<br/>
		/// Flags: none in PVZGW3, Roboto.<br/>
		/// </remarks>
		IHdrSetting? Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
