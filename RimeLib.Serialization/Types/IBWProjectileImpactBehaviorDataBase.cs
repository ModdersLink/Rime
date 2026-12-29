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
	/// BWProjectileImpactBehaviorDataBase, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWProjectileImpactBehaviorDataBase :
		IBWProjectileBehaviorDataBase
	{
		/// <remarks>
		/// ImpactEffect: 'EffectBlueprint' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IEffectBlueprint? ImpactEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterImpactEffect: 'EffectBlueprint' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IEffectBlueprint? WaterImpactEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterImpactEffectOrientation: 'BWProjectileEffectOrientation' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 5 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		BWProjectileEffectOrientation CharacterImpactEffectOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterImpactEffectOrientation: 'BWProjectileEffectOrientation' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 3 in Beyond, Morrison.<br/>
		/// </remarks>
		BWProjectileEffectOrientation WaterImpactEffectOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactEffectOrientation: 'BWProjectileEffectOrientation' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		BWProjectileEffectOrientation ImpactEffectOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPair: 'MaterialDecl' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { Packed: 0 } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IMaterialDecl MaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopOnImpact: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: true in Beyond, Morrison.<br/>
		/// </remarks>
		bool StopOnImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerDetonationOnImpact: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: true in Beyond, Morrison.<br/>
		/// </remarks>
		bool TriggerDetonationOnImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestroyProjectileOnImpact: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool DestroyProjectileOnImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalAudio: 'BWAudioPlayback' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { EventToTriggerOnStop: null, EventToTriggerOnStart: null, Sound: null, DefaultStop: false, DefaultStart: false } in Morrison.<br/>
		/// </remarks>
		IBWAudioPlayback AdditionalAudio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionalImpactEffects: 'ConditionalProjectileEffect[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IConditionalProjectileEffect> ConditionalImpactEffects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayAdditionalImpactAudio: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool PlayAdditionalImpactAudio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
