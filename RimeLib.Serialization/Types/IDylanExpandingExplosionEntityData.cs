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
	/// DylanExpandingExplosionEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDylanExpandingExplosionEntityData :
		IDylanEffectExplosionEntityData
	{
		/// <remarks>
		/// ExpandingExplosionSound: 'BWAudioPlayback' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { EventToTriggerOnStop: null, EventToTriggerOnStart: null, Sound: null, DefaultStop: false, DefaultStart: false } in Morrison.<br/>
		/// </remarks>
		IBWAudioPlayback ExpandingExplosionSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrowthDuration: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.1 in Morrison.<br/>
		/// </remarks>
		float GrowthDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinalRadius: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.1 in Morrison.<br/>
		/// </remarks>
		float FinalRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinalDuration: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float FinalDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialRadius: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.1 in Morrison.<br/>
		/// </remarks>
		float InitialRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCurrentRadiusForDamageFalloff: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool UseCurrentRadiusForDamageFalloff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
