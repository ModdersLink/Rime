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
	/// WarehouseItemDataProviderEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IWarehouseItemDataProviderEntityData :
		IEntityData
	{
		/// <remarks>
		/// VehicleSelectRestrictions: 'VehicleSelectRestrictionSettings' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { AllowedRaceVehicleIds: null, ImpoundedRaceVehicleStringId: "", DisallowedVehicleCustomizationIds: null, DisallowedRaceVehicleIds: null, DisallowedVehicleCustomizationStringId: "", DisallowedRaceVehicleStringId: "", JackedRaceVehicleStringId: "", AllowedVehicleCustomizationIds: null, GarageToUse: 0, IgnoreJackedVehicleStatus: true, AllowImpoundedVehicles: true, DisplayDisallowedVehiclesInVehicleSelect: false } in Excalibur.<br/>
		/// </remarks>
		IVehicleSelectRestrictionSettings VehicleSelectRestrictions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultFocusedVehicleItem: 'ItemWrt' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IItemWrt? DefaultFocusedVehicleItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockVehiclesBeyondThisTierString: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string LockVehiclesBeyondThisTierString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeVehicleItem: 'ItemWrt' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IItemWrt? IncludeVehicleItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeVehicleItem: 'ItemWrt' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IItemWrt? ExcludeVehicleItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockVehiclesBeyondThisTier: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool LockVehiclesBeyondThisTier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReverseItemOrder: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool ReverseItemOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGenerateTierIndexList: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsGenerateTierIndexList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceIncludedVehicleItem: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool ForceIncludedVehicleItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeVehiclesUpToVehicleTier: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IncludeVehiclesUpToVehicleTier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeVehicleItemIfPlayerOwnsVehicleOfSameTier: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IncludeVehicleItemIfPlayerOwnsVehicleOfSameTier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
