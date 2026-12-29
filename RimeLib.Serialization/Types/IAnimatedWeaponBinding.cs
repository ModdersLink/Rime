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
	/// AnimatedWeaponBinding, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, Contact, Incom, Kingston, Walrus, ValueType in Glacier, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IAnimatedWeaponBinding
	{
		/// <remarks>
		/// Deploy: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef Deploy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltDeploy: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef AltDeploy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Undeploy: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef Undeploy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickSwitch: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef QuickSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reload: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef Reload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltReload: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef AltReload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadStage: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef ReloadStage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadShotgun: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef ReloadShotgun
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadInfoType: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef ReloadInfoType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadAnimType: 'AntRef' in Casablanca, MOHW.<br/>
		/// Flags: Blittable in Casablanca, none in MOHW.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef ReloadAnimType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fire: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef Fire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireSingle: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef FireSingle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireHoldAndRelease: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef FireHoldAndRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireHoldAndReleaseTrigger: 'AntRef' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef FireHoldAndReleaseTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireSimple: 'AntRef' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef FireSimple
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireLogicType: 'AntRef' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef FireLogicType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstShotSpawned: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef FirstShotSpawned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoltAction: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef BoltAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltBoltAction: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef AltBoltAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PumpAction: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef PumpAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeAttack: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef MeleeAttack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickThrow: 'AntRef' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef QuickThrow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayedQuickThrow: 'AntRef' in Casablanca, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef DelayedQuickThrow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickThrowType: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef QuickThrowType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CancelHoldAndRelease: 'AntRef' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef CancelHoldAndRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepairToolHitType: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef RepairToolHitType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstructionAnimationType: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef ConstructionAnimationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultConstructionAnimationType: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef DefaultConstructionAnimationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeWeaponId: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef MeleeWeaponId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimBody: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef AimBody
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysAimHead: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef AlwaysAimHead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OneHanded: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef OneHanded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OneHandedAiming: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef OneHandedAiming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingEnabled: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef AimingEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowerGun: 'AntRef' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef LowerGun
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BreathControl: 'AntRef' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef BreathControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RflType: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef RflType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PstlType: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef PstlType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HgrType: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef HgrType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ATType: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef ATType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShgType: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef ShgType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LMGType: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef LMGType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BagType: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef BagType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnpType: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef SnpType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Zoom: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef Zoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CantedZoom: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef CantedZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedZoom: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef SupportedZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagnifierSightToggle: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef MagnifierSightToggle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimBodyWeight: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef AimBodyWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableZoomToggleWeight: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef DisableZoomToggleWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomParameter: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef ZoomParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomScaleFactor: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef ZoomScaleFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dispersion: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef Dispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomOutSpeed: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef ZoomOutSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomInSpeed: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef ZoomInSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnDeploySpeed: 'AntRef' in Casablanca, Contact, Havana, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef UnDeploySpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeploySpeed: 'AntRef' in Casablanca, Contact, Havana, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef DeploySpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadSpeed: 'AntRef' in Casablanca, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef ReloadSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightEnabled: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef LightEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireModeChanged: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef FireModeChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimType: 'AntRef' in Casablanca, Contact, Havana, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef AnimType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GripType_LH: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef GripType_LH
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GripType_RH: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef GripType_RH
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunDown: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef GunDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSwitchingToWeaponInWater: 'AntRef' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef AllowSwitchingToWeaponInWater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfBulletsLeftInGun: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef NumberOfBulletsLeftInGun
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BulletsLeftInGun: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef BulletsLeftInGun
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbortVehicleDeploy: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef AbortVehicleDeploy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizeWeapon: 'AntRef' in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IAntRef CustomizeWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizeWeaponSwitch: 'AntRef' in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IAntRef CustomizeWeaponSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipReload: 'AntRef' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef ClipReload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadOutro: 'AntRef' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef ReloadOutro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltMagazine: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef AltMagazine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfSupplyType: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef SelfSupplyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponActionESIG: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef WeaponActionESIG
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSprinting: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef IsSprinting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreparingToBash: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef PreparingToBash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JustStartedSprinting: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef JustStartedSprinting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KickbackMagnitudeFactor: 'AntRef' in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IAntRef KickbackMagnitudeFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KickbackSpeedFactor: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef KickbackSpeedFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushbackFactor: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef PushbackFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedHipPosition: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef SupportedHipPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedZoomPosition: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef SupportedZoomPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomingTime: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef ZoomingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerZoomGunTwitch: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef TriggerZoomGunTwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponChooserSignal: 'AntRef' in Casablanca, Contact, Havana, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw, Whiteshark, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef WeaponChooserSignal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponClassSignal: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef WeaponClassSignal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetX: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef OffsetX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetY: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef OffsetY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetZ: 'AntRef' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef OffsetZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetRotationX: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef OffsetRotationX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawOffset: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef YawOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchOffset: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef PitchOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponLagPivotOffset: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef WeaponLagPivotOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIAllowFire: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef AIAllowFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIAllowWeaponSwitch: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef AIAllowWeaponSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIAltFireFromAnt: 'AntRef' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef AIAltFireFromAnt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrowAtTargetRelativeYaw: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef ThrowAtTargetRelativeYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrowAtTargetRelativePitch: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef ThrowAtTargetRelativePitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleZeroingMode: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef CycleZeroingMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoAnimationForNextWeaponState: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef NoAnimationForNextWeaponState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextWeaponIndex: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef NextWeaponIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShakeAmount: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef ShakeAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterofShaking: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef CenterofShaking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Heat: 'AntRef' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef Heat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Overheated: 'AntRef' in Casablanca, Glacier, Kingston, PVZGW2, PVZGW3, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Kingston, PVZGW2, Tunguska, none in Glacier, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, PVZGW2, PVZGW3, Tunguska, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef Overheated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomGunswayPositionX: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef ZoomGunswayPositionX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomGunswayPositionY: 'AntRef' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IAntRef ZoomGunswayPositionY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagazineCapacity: 'AntRef' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef MagazineCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimTargetPosBody: 'AntRef' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef AimTargetPosBody
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BulletPhase: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef BulletPhase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployTriggered: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef DeployTriggered
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoltActionShotsCount: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef BoltActionShotsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomMode: 'AntRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef ZoomMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SightTypeEnum: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef SightTypeEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoltActionSpeed: 'AntRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef BoltActionSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FiredOnceThisFrame: 'AntRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef FiredOnceThisFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagCapacity: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef MagCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfBulletsLeftInMag: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef NumberOfBulletsLeftInMag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x75e1a199: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef _field_0x75e1a199
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoltActionTime: 'AntRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef BoltActionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickThrowFireHoldAndRelease: 'AntRef' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana.<br/>
		/// </remarks>
		IAntRef QuickThrowFireHoldAndRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickThrowFireSingle: 'AntRef' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana.<br/>
		/// </remarks>
		IAntRef QuickThrowFireSingle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickThrowSpecificWeapon: 'AntRef' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana.<br/>
		/// </remarks>
		IAntRef QuickThrowSpecificWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReputationFastReady: 'AntRef' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana.<br/>
		/// </remarks>
		IAntRef ReputationFastReady
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReputationDeploySpeed: 'AntRef' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana.<br/>
		/// </remarks>
		IAntRef ReputationDeploySpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReputationUndeploySpeed: 'AntRef' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana.<br/>
		/// </remarks>
		IAntRef ReputationUndeploySpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReputationReloadSpeed: 'AntRef' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana.<br/>
		/// </remarks>
		IAntRef ReputationReloadSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIAllowSecondaryDraw: 'AntRef' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana.<br/>
		/// </remarks>
		IAntRef AIAllowSecondaryDraw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GripPoseEnable: 'AntRef' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef GripPoseEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponType: 'AntRef' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef WeaponType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireSwitchblade: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef FireSwitchblade
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DropMk19: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef DropMk19
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeHit: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef MeleeHit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeBeat: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef MeleeBeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireModeType: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef FireModeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondOpticsChanged: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef SecondOpticsChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondOpticsActive: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef SecondOpticsActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LHGripType: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef LHGripType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachExplosive: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef AttachExplosive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrowExplosive: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef ThrowExplosive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReclaimExplosive: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef ReclaimExplosive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOverHeated: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef IsOverHeated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFirstDrawn: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef IsFirstDrawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressorOn: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef SuppressorOn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressorAnimEnable: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef SuppressorAnimEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeanAmount: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef LeanAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeekAmount: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef PeekAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSprintSliding: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef IsSprintSliding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeavyHitterActive: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef HeavyHitterActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeavyHitterWasActive: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef HeavyHitterWasActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFastSprint: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef UseFastSprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSlowSprint: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef UseSlowSprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFlashBanged: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef IsFlashBanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideSuppressor3p: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef HideSuppressor3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideGrenadeLaucher3p: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef HideGrenadeLaucher3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideForeGrip3p: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef HideForeGrip3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideNormalMag3p: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef HideNormalMag3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideCMag3p: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef HideCMag3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StockOn: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef StockOn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StockAnimEnable: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef StockAnimEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KickBackInIronSight: 'AntRef' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// Default: { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef KickBackInIronSight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsRappeling: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef IsRappeling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsArming: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef IsArming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDisarming: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef IsDisarming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dispose: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef Dispose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsReloading: 'AntRef' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { AssetId: -1 } in NFS12.<br/>
		/// </remarks>
		IAntRef IsReloading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsReloadingShotgun: 'AntRef' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { AssetId: -1 } in NFS12.<br/>
		/// </remarks>
		IAntRef IsReloadingShotgun
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsReloadingPossibleShorterReload: 'AntRef' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { AssetId: -1 } in NFS12.<br/>
		/// </remarks>
		IAntRef IsReloadingPossibleShorterReload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTwoAnimationReload: 'AntRef' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { AssetId: -1 } in NFS12.<br/>
		/// </remarks>
		IAntRef UseTwoAnimationReload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShootingTime: 'AntRef' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { AssetId: -1 } in NFS12.<br/>
		/// </remarks>
		IAntRef ShootingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShootingWeight: 'AntRef' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { AssetId: -1 } in NFS12.<br/>
		/// </remarks>
		IAntRef ShootingWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsShooting: 'AntRef' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { AssetId: -1 } in NFS12.<br/>
		/// </remarks>
		IAntRef IsShooting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerPostAutomaticDip: 'AntRef' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { AssetId: -1 } in NFS12.<br/>
		/// </remarks>
		IAntRef TriggerPostAutomaticDip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponCostumeChooserSignal: 'AntRef' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntRef WeaponCostumeChooserSignal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PercentOfBulletsLeftInGun: 'AntRef' in PVZGW2.<br/>
		/// Flags: Blittable in PVZGW2.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW2.<br/>
		/// </remarks>
		IAntRef PercentOfBulletsLeftInGun
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadCancelled: 'AntRef' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW3.<br/>
		/// </remarks>
		IAntRef ReloadCancelled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargeProgress: 'AntRef' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW3.<br/>
		/// </remarks>
		IAntRef ChargeProgress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatLevel: 'AntRef' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW3.<br/>
		/// </remarks>
		IAntRef HeatLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentProjectileIndex: 'AntRef' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// Default: { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef CurrentProjectileIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreFiring: 'AntRef' in Warsaw.<br/>
		/// Flags: Blittable in Warsaw.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Warsaw.<br/>
		/// </remarks>
		IAntRef PreFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagnifierSightIsUp: 'AntRef' in Warsaw.<br/>
		/// Flags: Blittable in Warsaw.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Warsaw.<br/>
		/// </remarks>
		IAntRef MagnifierSightIsUp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
