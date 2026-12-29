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
	/// PickupEntityData, declared in Casablanca, Contact, Excalibur, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Excalibur, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPickupEntityData :
		IGamePhysicsEntityData,
		IEntityData,
		IGameComponentEntityData
	{
		/// <summary>
		/// The type of PickupEntityData.PhysicsBlueprint, which differs between games.
		/// </summary>
		/// <remarks>
		/// IObjectBlueprint?: 'ObjectBlueprint' from Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union PhysicsBlueprintUnion(IObjectBlueprint?, IDataContainer?);

		/// <summary>
		/// The type of PickupEntityData.Mesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMeshAsset?: 'MeshAsset' from Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Contact, Incom, Morrison, Walrus.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union MeshUnion(IMeshAsset?, IMeshBaseAsset?, IDataContainer?);

		/// <remarks>
		/// PhysicsBlueprint: 'ObjectBlueprint' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		PhysicsBlueprintUnion PhysicsBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mesh: 'MeshAsset' in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark, 'MeshBaseAsset' in Contact, Incom, Morrison, Walrus, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, MOHW, Morrison, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		MeshUnion Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreferredWeaponSlot: 'UInt32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint PreferredWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToLive: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeToLive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToLiveWhenOutOfAmmo: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float TimeToLiveWhenOutOfAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconName: 'CString' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: "interaction.default" in Casablanca, "" in Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string IconName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRandomSpareAmmoPercent: 'Int32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int MinRandomSpareAmmoPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRandomSpareAmmoPercent: 'Int32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int MaxRandomSpareAmmoPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRandomClipAmmoPercent: 'Int32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int MinRandomClipAmmoPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRandomClipAmmoPercent: 'Int32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int MaxRandomClipAmmoPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomizeAmmoOnDropForPlayer: 'PickupPlayerEnum' in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, Venice.<br/>
		/// Default: 3 in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		PickupPlayerEnum RandomizeAmmoOnDropForPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionRadius: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 2.5 in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float InteractionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayWithinRadius: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 25.0 in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DisplayWithinRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TacticalRadius: 'Float32' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 200.0 in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TacticalRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGhost: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool IsGhost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWeaponMesh: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseWeaponMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWeaponPickupSettings: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool UseWeaponPickupSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnspawnOnPickup: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UnspawnOnPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnspawnOnAmmoPickup: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UnspawnOnAmmoPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentIsStatic: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ContentIsStatic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionIsStatic: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool PositionIsStatic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPickup: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AllowPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPickupWhenOutOfAmmo: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool AllowPickupWhenOutOfAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPickupDuplicateGadget: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool AllowPickupDuplicateGadget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreNullWeaponSlots: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IgnoreNullWeaponSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceWeaponSlotSelection: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ForceWeaponSlotSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetAsActiveWeaponSlot: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool SetAsActiveWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayInMiniMap: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, true in Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool DisplayInMiniMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasAutomaticAmmoPickup: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool HasAutomaticAmmoPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TryPickupAmmoOnPickup: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool TryPickupAmmoOnPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplaceAllContent: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ReplaceAllContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DropWeaponSlotsOnPickup: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool DropWeaponSlotsOnPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveWeaponOnDrop: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool RemoveWeaponOnDrop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDisplayWithinRadius: 'Boolean' in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseDisplayWithinRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeepAmmoState: 'Boolean' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool KeepAmmoState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToShowWeaponMesh: 'Float32' in Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 10.0 in Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeToShowWeaponMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DropSpawnOffset: 'Vec3' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Havana.<br/>
		/// </remarks>
		IVec3 DropSpawnOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayTypeInScanner: 'PickupScannerType' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 3 in Havana.<br/>
		/// </remarks>
		PickupScannerType DisplayTypeInScanner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Alpha: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.75 in Havana.<br/>
		/// </remarks>
		float Alpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayInScanner: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool DisplayInScanner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowHintIfOccluded: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool ShowHintIfOccluded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowInteractionIfOccluded: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool AllowInteractionIfOccluded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoNotSwitchActiveSlotAfterPickup: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool DoNotSwitchActiveSlotAfterPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionAngle: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float InteractionAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoDropOverrides: 'AmmoDropOverride[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IAmmoDropOverride> AmmoDropOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Impulse: 'Vec3' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec3 Impulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshBlueprint: 'ObjectBlueprint' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IObjectBlueprint? MeshBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VacuumHeightCurve: 'FloatCurve' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatCurve? VacuumHeightCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnImpulse: 'RandomizedImpulse' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IRandomizedImpulse? SpawnImpulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VacuumTime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float VacuumTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lifetime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float Lifetime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickupCategory: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1 in Morrison.<br/>
		/// </remarks>
		int PickupCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoVacuumRetryTime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 5.0 in Morrison.<br/>
		/// </remarks>
		float AutoVacuumRetryTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VacuumRadius: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 10.0 in Morrison.<br/>
		/// </remarks>
		float VacuumRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickupRadius: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.5 in Morrison.<br/>
		/// </remarks>
		float PickupRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeUntilDragIncreases: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2.0 in Morrison.<br/>
		/// </remarks>
		float TimeUntilDragIncreases
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VacuumHeightModifier: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.15 in Morrison.<br/>
		/// </remarks>
		float VacuumHeightModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestroyTime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 5.0 in Morrison.<br/>
		/// </remarks>
		float DestroyTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoPickupRetryTime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float AutoPickupRetryTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPair: 'MaterialDecl' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Packed: 0 } in Morrison.<br/>
		/// </remarks>
		IMaterialDecl MaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VacuumOnGroundCollision: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool VacuumOnGroundCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoVacuumConfirmEnabled: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool AutoVacuumConfirmEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientDynamicPhysicsBody: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ClientDynamicPhysicsBody
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoPickupConfirmEnabled: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool AutoPickupConfirmEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionEnabled: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool CollisionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoPickupRequestEnabled: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool AutoPickupRequestEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendPlayerInEventOnPickup: 'Boolean' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool SendPlayerInEventOnPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
