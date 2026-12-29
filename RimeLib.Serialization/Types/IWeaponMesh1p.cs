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
	/// WeaponMesh1p, declared in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponMesh1p
	{
		/// <summary>
		/// The type of WeaponMesh1p.Mesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISkinnedMeshAsset?: 'SkinnedMeshAsset' from Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Kingston.<br/>
		/// </remarks>
		public union MeshUnion(ISkinnedMeshAsset?, IMeshBaseAsset?);

		/// <summary>
		/// The type of WeaponMesh1p.MeshZoom, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISkinnedMeshAsset?: 'SkinnedMeshAsset' from Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Kingston.<br/>
		/// </remarks>
		public union MeshZoomUnion(ISkinnedMeshAsset?, IMeshBaseAsset?);

		/// <remarks>
		/// Mesh: 'SkinnedMeshAsset' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, 'MeshBaseAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		MeshUnion Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshZoom: 'SkinnedMeshAsset' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, 'MeshBaseAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		MeshZoomUnion MeshZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
