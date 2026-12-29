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
	/// DropWeaponComponentData, declared in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IDropWeaponComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <summary>
		/// The type of DropWeaponComponentData.DeathPickup, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPickupEntityAsset?: 'PickupEntityAsset' from Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union DeathPickupUnion(IPickupEntityAsset?, IDataContainer?);

		/// <summary>
		/// The type of DropWeaponComponentData.Pickup, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPickupEntityAsset?: 'PickupEntityAsset' from Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union PickupUnion(IPickupEntityAsset?, IDataContainer?);

		/// <summary>
		/// The type of DropWeaponComponentData.ActionIdentifier, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from MOHW, Venice.<br/>
		/// </remarks>
		public union ActionIdentifierUnion(int, EntryInputActionEnum);

		/// <summary>
		/// The type of DropWeaponComponentData.ExcludedWeaponSlots, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;WeaponSlot&gt;: 'WeaponSlot[]' from Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;int&gt;: 'Int32[]' from MOHW.<br/>
		/// </remarks>
		public union ExcludedWeaponSlotsUnion(IList<WeaponSlot>, IList<int>);

		/// <remarks>
		/// DeathPickup: 'PickupEntityAsset' in Casablanca, Havana, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		DeathPickupUnion DeathPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceMinimumVelocity: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 2.0 in Casablanca.<br/>
		/// </remarks>
		float ForceMinimumVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitVelocity: 'RandomVelocityRange' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { Min: 2.0, Max: 2.0 } in Casablanca.<br/>
		/// </remarks>
		IRandomVelocityRange HitVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForwardVelocity: 'RandomVelocityRange' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { Min: 2.0, Max: 2.0 } in Casablanca.<br/>
		/// </remarks>
		IRandomVelocityRange ForwardVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpVelocity: 'RandomVelocityRange' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { Min: 2.0, Max: 2.0 } in Casablanca.<br/>
		/// </remarks>
		IRandomVelocityRange UpVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DropWeaponAfterTime: 'Float32' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.1 in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float DropWeaponAfterTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pickup: 'PickupEntityAsset' in Casablanca, Havana, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		PickupUnion Pickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionIdentifier: 'Int32' in Casablanca, Havana, Tunguska, Warsaw, 'EntryInputActionEnum' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: -1341426433 in Casablanca, Havana, Tunguska, Warsaw, 128 in Venice.<br/>
		/// </remarks>
		ActionIdentifierUnion ActionIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponDropTime: 'Float32' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.5 in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float WeaponDropTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludedWeaponSlots: 'WeaponSlot[]' in Casablanca, Havana, Tunguska, Venice, Warsaw, 'Int32[]' in MOHW.<br/>
		/// Flags: none in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ExcludedWeaponSlotsUnion ExcludedWeaponSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListenToAnimationWeaponDropSignal: 'Boolean' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool ListenToAnimationWeaponDropSignal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireWeaponSlotEmpty: 'Boolean' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool RequireWeaponSlotEmpty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowDropWeaponOnAction: 'Boolean' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool AllowDropWeaponOnAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisposableWeaponSlot: 'UInt32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		uint DisposableWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
