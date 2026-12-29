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
	/// LightFixtureAnimationControllerRandomNoiseKeyframe, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface ILightFixtureAnimationControllerRandomNoiseKeyframe :
		ILightFixtureAnimationControllerKeyframe
	{
		/// <summary>
		/// The type of LightFixtureAnimationControllerRandomNoiseKeyframe.StateVariable, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEATVariable?: 'EATVariable' from Beyond.<br/>
		/// ILFVariable?: 'LFVariable' from Glacier.<br/>
		/// </remarks>
		public union StateVariableUnion(IEATVariable?, ILFVariable?);

		/// <remarks>
		/// StateVariable: 'EATVariable' in Beyond, 'LFVariable' in Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		StateVariableUnion StateVariable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoiseFrequency: 'Float32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 0.5 in Beyond, Glacier.<br/>
		/// </remarks>
		float NoiseFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoiseMagnitude: 'Float32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Glacier.<br/>
		/// </remarks>
		float NoiseMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoiseOctaves: 'Int32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 2 in Beyond, Glacier.<br/>
		/// </remarks>
		int NoiseOctaves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
