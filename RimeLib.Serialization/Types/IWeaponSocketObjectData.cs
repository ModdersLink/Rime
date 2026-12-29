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
	/// WeaponSocketObjectData, declared in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponSocketObjectData :
		ISocketObjectDataBase
	{
		/// <summary>
		/// The type of WeaponSocketObjectData.Used1p, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAsset?: 'Asset' from Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// ISpatialPrefabBlueprint?: 'SpatialPrefabBlueprint' from Kingston.<br/>
		/// </remarks>
		public union Used1pUnion(IAsset?, ISpatialPrefabBlueprint?);

		/// <summary>
		/// The type of WeaponSocketObjectData.Used1pZoom, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAsset?: 'Asset' from Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// ISpatialPrefabBlueprint?: 'SpatialPrefabBlueprint' from Kingston.<br/>
		/// </remarks>
		public union Used1pZoomUnion(IAsset?, ISpatialPrefabBlueprint?);

		/// <summary>
		/// The type of WeaponSocketObjectData.Used3p, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAsset?: 'Asset' from Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// ISpatialPrefabBlueprint?: 'SpatialPrefabBlueprint' from Kingston.<br/>
		/// </remarks>
		public union Used3pUnion(IAsset?, ISpatialPrefabBlueprint?);

		/// <summary>
		/// The type of WeaponSocketObjectData.Used3pZoom, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAsset?: 'Asset' from Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// ISpatialPrefabBlueprint?: 'SpatialPrefabBlueprint' from Kingston.<br/>
		/// </remarks>
		public union Used3pZoomUnion(IAsset?, ISpatialPrefabBlueprint?);

		/// <summary>
		/// The type of WeaponSocketObjectData.Asset1p, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IAsset?: 'Asset' from NFS12, Venice.<br/>
		/// </remarks>
		public union Asset1pUnion(IDataContainer?, IAsset?);

		/// <summary>
		/// The type of WeaponSocketObjectData.Asset1pzoom, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IAsset?: 'Asset' from NFS12, Venice.<br/>
		/// </remarks>
		public union Asset1pzoomUnion(IDataContainer?, IAsset?);

		/// <summary>
		/// The type of WeaponSocketObjectData.Asset3p, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IAsset?: 'Asset' from NFS12, Venice.<br/>
		/// </remarks>
		public union Asset3pUnion(IDataContainer?, IAsset?);

		/// <remarks>
		/// Used1p: 'Asset' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, 'SpatialPrefabBlueprint' in Kingston.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		Used1pUnion Used1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Used1pZoom: 'Asset' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, 'SpatialPrefabBlueprint' in Kingston.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		Used1pZoomUnion Used1pZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Used3p: 'Asset' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, 'SpatialPrefabBlueprint' in Kingston.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		Used3pUnion Used3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Used3pZoom: 'Asset' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, 'SpatialPrefabBlueprint' in Kingston.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		Used3pZoomUnion Used3pZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsedCommon: 'Asset' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAsset? UsedCommon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferencedAssetHashes: 'UInt32[]' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		IList<uint> ReferencedAssetHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferencedTextureAssetHashes: 'UInt32[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<uint> ReferencedTextureAssetHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset1p: 'DataContainer' in MOHW, 'Asset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		Asset1pUnion Asset1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset1pzoom: 'DataContainer' in MOHW, 'Asset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		Asset1pzoomUnion Asset1pzoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset3p: 'DataContainer' in MOHW, 'Asset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		Asset3pUnion Asset3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartToShow3P: 'WeaponPartBone' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		WeaponPartBone PartToShow3P
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizationReferenceUnlock: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? CustomizationReferenceUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredUnlock: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? RequiredUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludingUnlocks: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> ExcludingUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedLogic: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? AdvancedLogic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderAdjustment: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? ShaderAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Use1PMeshInPrimaryZoom: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool Use1PMeshInPrimaryZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Use1PMeshInSecondaryZoom: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool Use1PMeshInSecondaryZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryZoomThreshold: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float SecondaryZoomThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
