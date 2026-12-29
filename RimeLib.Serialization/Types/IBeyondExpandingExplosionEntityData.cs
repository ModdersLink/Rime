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
	/// BeyondExpandingExplosionEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// Default of ExplosionEntityData.BlastRadius: 0.0 in Beyond.<br/>
	/// </remarks>
	public interface IBeyondExpandingExplosionEntityData :
		IBeyondEffectExplosionEntityData
	{
		/// <remarks>
		/// ExpandingExplosionSound: 'BWAudioPlayback' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { EventToTriggerOnStop: null, Sound: null, EventToTriggerOnStart: null, DefaultStop: false, DefaultStart: false } in Beyond.<br/>
		/// </remarks>
		IBWAudioPlayback ExpandingExplosionSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrowthDuration: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.1 in Beyond.<br/>
		/// </remarks>
		float GrowthDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialRadius: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.1 in Beyond.<br/>
		/// </remarks>
		float InitialRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinalRadius: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.1 in Beyond.<br/>
		/// </remarks>
		float FinalRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinalDuration: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float FinalDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCurrentRadiusForDamageFalloff: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool UseCurrentRadiusForDamageFalloff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
