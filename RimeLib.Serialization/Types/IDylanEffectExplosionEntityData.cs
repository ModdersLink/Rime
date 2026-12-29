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
	/// DylanEffectExplosionEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDylanEffectExplosionEntityData :
		IDylanExplosionEntityData
	{
		/// <remarks>
		/// OnExplosionSound: 'BWAudioPlayback' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { EventToTriggerOnStop: null, EventToTriggerOnStart: null, Sound: null, DefaultStop: false, DefaultStart: false } in Morrison.<br/>
		/// </remarks>
		IBWAudioPlayback OnExplosionSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageTickRate: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.1 in Morrison.<br/>
		/// </remarks>
		float DamageTickRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyDamageOnce: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool ApplyDamageOnce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeShooter: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool ExcludeShooter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
