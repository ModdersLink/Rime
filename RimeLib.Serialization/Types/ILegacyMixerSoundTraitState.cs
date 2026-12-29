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
	/// LegacyMixerSoundTraitState, declared in Beyond, Excalibur, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison.<br/>
	/// </remarks>
	public interface ILegacyMixerSoundTraitState
	{
		/// <remarks>
		/// Mixer: 'MixerAsset' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		IMixerAsset? Mixer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MixerInstance: 'UInt64' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		ulong MixerInstance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
