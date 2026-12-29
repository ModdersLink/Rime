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
	/// CharacterStateHealthBinding, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface ICharacterStateHealthBinding
	{
		/// <summary>
		/// The type of CharacterStateHealthBinding.HitBodyPartChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union HitBodyPartChannelUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of CharacterStateHealthBinding.HitDirectionChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union HitDirectionChannelUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of CharacterStateHealthBinding.HitByWeaponTypeChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union HitByWeaponTypeChannelUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of CharacterStateHealthBinding.HitByDamageTypeChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union HitByDamageTypeChannelUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of CharacterStateHealthBinding.IsMeleeVictimChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union IsMeleeVictimChannelUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of CharacterStateHealthBinding.HealthStateChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union HealthStateChannelUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of CharacterStateHealthBinding.ImpulseOrigin, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicTransformChannelData?: 'CharacterStatePublicTransformChannelData' from Kingston.<br/>
		/// </remarks>
		public union ImpulseOriginUnion(ITransformChannelData?, ICharacterStatePublicTransformChannelData?);

		/// <summary>
		/// The type of CharacterStateHealthBinding.IsExplosionDamageChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union IsExplosionDamageChannelUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of CharacterStateHealthBinding.RandomValueChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union RandomValueChannelUnion(IFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <remarks>
		/// IsDownedChannel: 'BoolChannelData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IBoolChannelData? IsDownedChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsManDownChannel: 'BoolChannelData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IBoolChannelData? IsManDownChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitBodyPartChannel: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		HitBodyPartChannelUnion HitBodyPartChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitDirectionChannel: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		HitDirectionChannelUnion HitDirectionChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitByWeaponTypeChannel: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		HitByWeaponTypeChannelUnion HitByWeaponTypeChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitByDamageTypeChannel: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		HitByDamageTypeChannelUnion HitByDamageTypeChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMeleeVictimChannel: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IsMeleeVictimChannelUnion IsMeleeVictimChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthStateChannel: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		HealthStateChannelUnion HealthStateChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseOrigin: 'TransformChannelData' in Casablanca, 'CharacterStatePublicTransformChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ImpulseOriginUnion ImpulseOrigin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsExplosionDamageChannel: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IsExplosionDamageChannelUnion IsExplosionDamageChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomValueChannel: 'FloatChannelData' in Casablanca, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		RandomValueChannelUnion RandomValueChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHealth: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? OverHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentHealthNormalized: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? CurrentHealthNormalized
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeathImpulse: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? DeathImpulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBledoutChannel: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? IsBledoutChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakeDamageInMandownChannel: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? TakeDamageInMandownChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthValueChannel: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? HealthValueChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHealth: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? MaxHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentArmorNormalized: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? CurrentArmorNormalized
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BleedoutProgressChannel: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? BleedoutProgressChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentArmor: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? CurrentArmor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxArmor: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? MaxArmor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveStateChannel: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? ReviveStateChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviverPlayerIdChannel: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? ReviverPlayerIdChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillerPlayerIdChannel: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? KillerPlayerIdChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipMandownChannel: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? SkipMandownChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAcceleratedBleedoutChannel: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? IsAcceleratedBleedoutChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverhealthCurrentlyUsed: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? OverhealthCurrentlyUsed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageInfoAvailableChannel: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? DamageInfoAvailableChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
