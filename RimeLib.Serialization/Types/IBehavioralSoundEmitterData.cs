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
	/// BehavioralSoundEmitterData, declared in Beyond, Excalibur, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IBehavioralSoundEmitterData :
		IBehavioralSoundData
	{
		/// <remarks>
		/// Sound: 'LegacyBaseSoundAsset' in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		ILegacyBaseSoundAsset? Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfEmitters: 'QualityScalableInt' in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Morrison, Talladega, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Low: 10, Medium: 10, High: 10, Ultra: 10 } in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IQualityScalableInt NumberOfEmitters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeWidth: 'Float32' in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Default: 150.0 in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float FadeWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeCurve: 'FadeCurveType' in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		FadeCurveType FadeCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyDistanceAttenuation: 'Boolean' in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool ApplyDistanceAttenuation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
