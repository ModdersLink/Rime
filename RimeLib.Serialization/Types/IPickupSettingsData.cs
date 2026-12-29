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
	/// PickupSettingsData, declared in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston, MOHW, NFS12, Tunguska, Venice, Blittable | ValueType in Contact, Havana, PVZGW1, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in Incom, Walrus.<br/>
	/// </remarks>
	public interface IPickupSettingsData
	{
		/// <summary>
		/// The type of PickupSettingsData.PickupWeaponMesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMeshAsset?: 'MeshAsset' from Casablanca, Tunguska.<br/>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Kingston.<br/>
		/// </remarks>
		public union PickupWeaponMeshUnion(IMeshAsset?, IMeshBaseAsset?);

		/// <remarks>
		/// MeshRenderOffset: 'Vec3' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { X: 0.0, Y: 0.0, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 MeshRenderOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshRenderRotation: 'Vec3' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 90.0 } in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { X: 0.0, Y: 0.0, Z: 90.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 MeshRenderRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickupMesh: 'ObjectBlueprint' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		IObjectBlueprint? PickupMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickupWeaponMesh: 'MeshAsset' in Casablanca, Tunguska, 'MeshBaseAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		PickupWeaponMeshUnion PickupWeaponMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDisposableWeapon: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool IsDisposableWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
