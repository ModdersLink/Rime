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
	/// GearBehavior_WeaponDataTemplate, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IGearBehavior_WeaponDataTemplate :
		ITemplate
	{
		/// <summary>
		/// The type of GearBehavior_WeaponDataTemplate.FireRateData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireRateDataBase?: 'FireRateDataBase' from Beyond.<br/>
		/// IDylanFireRateDataBase?: 'DylanFireRateDataBase' from Morrison.<br/>
		/// </remarks>
		public union FireRateDataUnion(IFireRateDataBase?, IDylanFireRateDataBase?);

		/// <summary>
		/// The type of GearBehavior_WeaponDataTemplate.AmmoData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAmmoDataBase?: 'AmmoDataBase' from Beyond.<br/>
		/// IDylanAmmoDataBase?: 'DylanAmmoDataBase' from Morrison.<br/>
		/// </remarks>
		public union AmmoDataUnion(IAmmoDataBase?, IDylanAmmoDataBase?);

		/// <summary>
		/// The type of GearBehavior_WeaponDataTemplate.HolsterData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IHolsterDataBase?: 'HolsterDataBase' from Beyond.<br/>
		/// IDylanHolsterDataBase?: 'DylanHolsterDataBase' from Morrison.<br/>
		/// </remarks>
		public union HolsterDataUnion(IHolsterDataBase?, IDylanHolsterDataBase?);

		/// <summary>
		/// The type of GearBehavior_WeaponDataTemplate.FireActionData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireActionDataBase?: 'FireActionDataBase' from Beyond.<br/>
		/// IDylanFireActionDataBase?: 'DylanFireActionDataBase' from Morrison.<br/>
		/// </remarks>
		public union FireActionDataUnion(IFireActionDataBase?, IDylanFireActionDataBase?);

		/// <remarks>
		/// FireRateData: 'FireRateDataBase' in Beyond, 'DylanFireRateDataBase' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		FireRateDataUnion FireRateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoData: 'AmmoDataBase' in Beyond, 'DylanAmmoDataBase' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		AmmoDataUnion AmmoData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponItem: 'WeaponData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IWeaponData? WeaponItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HolsterData: 'HolsterDataBase' in Beyond, 'DylanHolsterDataBase' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		HolsterDataUnion HolsterData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireActionData: 'FireActionDataBase' in Beyond, 'DylanFireActionDataBase' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		FireActionDataUnion FireActionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingData: 'AimingDataBase' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IAimingDataBase? AimingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasAimingData: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasAimingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasFireActionData: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasFireActionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasFireRateData: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasFireRateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasHolsterData: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasHolsterData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasWeaponItem: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool HasWeaponItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasAmmoData: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasAmmoData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraData: 'DylanWeaponCameraDataBase' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDylanWeaponCameraDataBase? CameraData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawData: 'AttachableComponentAttachmentOverride' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAttachableComponentAttachmentOverride? DrawData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDrawData: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool HasDrawData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCameraData: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool HasCameraData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
