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
	/// LegacyMixerSoundTraitData, declared in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
	/// Default of SoundTraitData.UpdatePreCondition: 1 in FC26, Glacier.<br/>
	/// </remarks>
	public interface ILegacyMixerSoundTraitData :
		ISoundTraitData
	{
		/// <remarks>
		/// Mixer: 'MixerAsset' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IMixerAsset? Mixer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
