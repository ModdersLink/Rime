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
	/// WorldAnchorSoundEmitterData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWorldAnchorSoundEmitterData :
		IWorldAnchorAudioBehaviorData
	{
		/// <remarks>
		/// Sound: 'LegacyBaseSoundAsset' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ILegacyBaseSoundAsset? Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindParameter: 'AudioGraphParameter' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IAudioGraphParameter? WindParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeCurve: 'FadeCurveType' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 2 in Beyond, Morrison.<br/>
		/// </remarks>
		FadeCurveType FadeCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyDistanceAttenuation: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool ApplyDistanceAttenuation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindMagnitudeParameter: 'AudioGraphParameter' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAudioGraphParameter? WindMagnitudeParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindVectorFieldTags: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		uint WindVectorFieldTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
