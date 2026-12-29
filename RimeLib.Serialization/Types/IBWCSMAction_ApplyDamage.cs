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
	/// BWCSMAction_ApplyDamage, declared in Beyond, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, DAI, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_ApplyDamage :
		IBWCSMAction
	{
		/// <summary>
		/// The type of BWCSMAction_ApplyDamage.Target, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEntityListProvider?: 'EntityListProvider' from Beyond.<br/>
		/// IEntityProvider?: 'EntityProvider' from Morrison.<br/>
		/// </remarks>
		public union TargetUnion(IEntityListProvider?, IEntityProvider?);

		/// <summary>
		/// The type of BWCSMAction_ApplyDamage.DamageInfo, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBeyondDamageData?: 'BeyondDamageData' from Beyond.<br/>
		/// IDylanDamageData?: 'DylanDamageData' from Morrison.<br/>
		/// </remarks>
		public union DamageInfoUnion(IBeyondDamageData?, IDylanDamageData?);

		/// <remarks>
		/// DamageDirection: 'Vector3Provider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IVector3Provider? DamageDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamagePosition: 'Vector3Provider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IVector3Provider? DamagePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageGiver: 'EntityProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IEntityProvider? DamageGiver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'EntityListProvider' in Beyond, 'EntityProvider' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		TargetUnion Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageInfo: 'BeyondDamageData' in Beyond, 'DylanDamageData' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		DamageInfoUnion DamageInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComputedDamage: 'Delegate_float' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { TargetScript: null, arguments: null, DefaultValue: 0.0 } in DAI.<br/>
		/// </remarks>
		IDelegate_float ComputedDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageFriendlies: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool DamageFriendlies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerDealtMessage: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool TriggerDealtMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerReceivedMessage: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool TriggerReceivedMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageLocation: 'Vector3Provider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IVector3Provider? DamageLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArmorHashes: 'UInt32[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<uint> ArmorHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Material: 'MaterialDecl' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Packed: 0 } in Morrison.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialGearSlot: 'ItemAttachSlot' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1 in Morrison.<br/>
		/// </remarks>
		ItemAttachSlot MaterialGearSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageArmorOnly: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool DamageArmorOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialIsSet: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool MaterialIsSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDamageLocationRelativeToTarget: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool IsDamageLocationRelativeToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
