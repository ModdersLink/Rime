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
	/// BWProjectileDetonationBehaviorDataBase, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWProjectileDetonationBehaviorDataBase :
		IBWProjectileBehaviorDataBase
	{
		/// <summary>
		/// The type of BWProjectileDetonationBehaviorDataBase.Explosion, which differs between games.
		/// </summary>
		/// <remarks>
		/// IExplosionEntityData?: 'ExplosionEntityData' from Beyond.<br/>
		/// IBWExplosionEntityData?: 'BWExplosionEntityData' from Morrison.<br/>
		/// </remarks>
		public union ExplosionUnion(IExplosionEntityData?, IBWExplosionEntityData?);

		/// <remarks>
		/// DetonationEffectProvider: 'DataContainerProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IDataContainerProvider? DetonationEffectProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldTriggerExplosion: 'BoolProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBoolProvider? ShouldTriggerExplosion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Explosion: 'ExplosionEntityData' in Beyond, 'BWExplosionEntityData' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ExplosionUnion Explosion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosionOrientation: 'DetonationOrientation' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		DetonationOrientation ExplosionOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonationEffectOrientation: 'BWProjectileEffectOrientation' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		BWProjectileEffectOrientation DetonationEffectOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterDetonationEffectOrientation: 'BWProjectileEffectOrientation' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 5 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		BWProjectileEffectOrientation CharacterDetonationEffectOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonateOnTimeOut: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: true in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool DetonateOnTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestroyProjectileOnDetonate: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: true in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool DestroyProjectileOnDetonate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestroyProjectileOnDetonateTelemetryEnabled: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool DestroyProjectileOnDetonateTelemetryEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonationEffect: 'EffectBlueprint' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IEffectBlueprint? DetonationEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionalDetonationEffects: 'ConditionalProjectileEffect[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IConditionalProjectileEffect> ConditionalDetonationEffects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDetonations: 'UInt16' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		ushort MaxDetonations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
