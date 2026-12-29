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
	/// CustomizePVZCharacterData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ICustomizePVZCharacterData :
		ICustomizeCharacterData,
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of CustomizePVZCharacterData.Weapons, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUnlockWeaponAndSlot&gt;: 'UnlockWeaponAndSlot[]' from PVZGW2.<br/>
		/// IList&lt;IWeaponAndSlot&gt;: 'WeaponAndSlot[]' from PVZGW3.<br/>
		/// </remarks>
		public union WeaponsUnion(IList<IUnlockWeaponAndSlot>, IList<IWeaponAndSlot>);

		/// <summary>
		/// The type of CustomizePVZCharacterData.Dismemberment, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IPVZDismembermentUnlockAsset?&gt;: 'PVZDismembermentUnlockAsset[]' from PVZGW2.<br/>
		/// IList&lt;IDismembermentCustomizationAsset?&gt;: 'DismembermentCustomizationAsset[]' from PVZGW3.<br/>
		/// </remarks>
		public union DismembermentUnion(IList<IPVZDismembermentUnlockAsset?>, IList<IDismembermentCustomizationAsset?>);

		/// <summary>
		/// The type of CustomizePVZCharacterData.Shield, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPVZShieldUnlockAsset?: 'PVZShieldUnlockAsset' from PVZGW2.<br/>
		/// IShieldCustomizationAsset?: 'ShieldCustomizationAsset' from PVZGW3.<br/>
		/// </remarks>
		public union ShieldUnion(IPVZShieldUnlockAsset?, IShieldCustomizationAsset?);

		/// <remarks>
		/// Weapons: 'UnlockWeaponAndSlot[]' in PVZGW2, 'WeaponAndSlot[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		WeaponsUnion Weapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveSlot: 'WeaponSlot' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 11 in PVZGW2, 13 in PVZGW3.<br/>
		/// </remarks>
		WeaponSlot ActiveSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideIsHealable: 'BoolOverrideValue' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		BoolOverrideValue OverrideIsHealable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideReviveHealthMultipliers: 'Float32[]' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<float> OverrideReviveHealthMultipliers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideUIObjectTagId: 'UInt32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		uint OverrideUIObjectTagId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizedAnimation: 'AntEnumeration' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntEnumeration? CustomizedAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideSpawnTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverrideSpawnTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideSpawnInputRestrictionTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverrideSpawnInputRestrictionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dismemberment: 'PVZDismembermentUnlockAsset[]' in PVZGW2, 'DismembermentCustomizationAsset[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		DismembermentUnion Dismemberment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shield: 'PVZShieldUnlockAsset' in PVZGW2, 'ShieldCustomizationAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ShieldUnion Shield
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldHealth: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float ShieldHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldAnimation: 'AntEnumeration' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntEnumeration? ShieldAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attachments: 'PVZAttachmentUnlockAsset[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IPVZAttachmentUnlockAsset?> Attachments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinScale: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MinScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxScale: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MaxScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceOverLabel: 'VoiceOverLabel' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IVoiceOverLabel? VoiceOverLabel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideMinHitReactionWeight: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverrideMinHitReactionWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideMinHitReactionWeightDamage: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverrideMinHitReactionWeightDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideMaxHitReactionWeightDamage: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverrideMaxHitReactionWeightDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeepCurrentActiveSlot: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool KeepCurrentActiveSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveAllExistingWeapons: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool RemoveAllExistingWeapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideManDownTime: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		new float OverrideManDownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attachables: 'AttachableCustomizationAsset[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IAttachableCustomizationAsset?> Attachables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualGroups: 'VisualCustomizations[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		new IList<IVisualCustomizations> VisualGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideTimeForCorpse: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		new float OverrideTimeForCorpse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideCriticalHealthThreshold: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		new float OverrideCriticalHealthThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideMaxHealth: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		new float OverrideMaxHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterSubType: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		uint CharacterSubType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraMeleeKillTime: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float ExtraMeleeKillTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearVisualState: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		new bool ClearVisualState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestoreToOriginalVisualState: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		new bool RestoreToOriginalVisualState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
