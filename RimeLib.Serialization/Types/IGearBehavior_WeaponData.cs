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
	/// GearBehavior_WeaponData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IGearBehavior_WeaponData :
		IGearBehaviorData
	{
		/// <summary>
		/// The type of GearBehavior_WeaponData.HolsterData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IHolsterDataBase?: 'HolsterDataBase' from Beyond.<br/>
		/// IDylanHolsterDataBase?: 'DylanHolsterDataBase' from Morrison.<br/>
		/// </remarks>
		public union HolsterDataUnion(IHolsterDataBase?, IDylanHolsterDataBase?);

		/// <summary>
		/// The type of GearBehavior_WeaponData.FireRateData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireRateDataBase?: 'FireRateDataBase' from Beyond.<br/>
		/// IDylanFireRateDataBase?: 'DylanFireRateDataBase' from Morrison.<br/>
		/// </remarks>
		public union FireRateDataUnion(IFireRateDataBase?, IDylanFireRateDataBase?);

		/// <summary>
		/// The type of GearBehavior_WeaponData.FireActionData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireActionDataBase?: 'FireActionDataBase' from Beyond.<br/>
		/// IDylanFireActionDataBase?: 'DylanFireActionDataBase' from Morrison.<br/>
		/// </remarks>
		public union FireActionDataUnion(IFireActionDataBase?, IDylanFireActionDataBase?);

		/// <summary>
		/// The type of GearBehavior_WeaponData.AmmoData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAmmoDataBase?: 'AmmoDataBase' from Beyond.<br/>
		/// IDylanAmmoDataBase?: 'DylanAmmoDataBase' from Morrison.<br/>
		/// </remarks>
		public union AmmoDataUnion(IAmmoDataBase?, IDylanAmmoDataBase?);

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
		/// AimingData: 'AimingDataBase' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IAimingDataBase? AimingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// FireActionData: 'FireActionDataBase' in Beyond, 'DylanFireActionDataBase' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		FireActionDataUnion FireActionData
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
	}
}
