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
	/// SubWorldData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISubWorldData :
		ISpatialPrefabBlueprint
	{
		/// <summary>
		/// The type of SubWorldData.RegistryContainer, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IRegistryContainer?: 'RegistryContainer' from NFS12, Venice.<br/>
		/// </remarks>
		public union RegistryContainerUnion(IDataContainer?, IRegistryContainer?);

		/// <remarks>
		/// Components: 'SubWorldDataComponent[]' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<ISubWorldDataComponent?> Components
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeMaterialGrid: 'MaterialGridData' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IMaterialGridData? RuntimeMaterialGrid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platforms: 'GamePlatform[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<GamePlatform> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceSetting: 'BlueprintPersistenceSetting' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		BlueprintPersistenceSetting PersistenceSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoAssetCollector: 'AutoAssetCollector' in Casablanca, Contact, DAI, Genesis, Havana, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAutoAssetCollector? AutoAssetCollector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsWin32SubLevel: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IsWin32SubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGen4aSubLevel: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IsGen4aSubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGen4bSubLevel: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IsGen4bSubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsLinuxSubLevel: 'Boolean' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IsLinuxSubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsXenonSubLevel: 'Boolean' in Casablanca, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IsXenonSubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPs3SubLevel: 'Boolean' in Casablanca, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IsPs3SubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAndroidSubLevel: 'Boolean' in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IsAndroidSubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsIOSSubLevel: 'Boolean' in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IsIOSSubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOSXSubLevel: 'Boolean' in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IsOSXSubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathfindingBlobs: 'PathfindingBlobAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPathfindingBlobAsset? PathfindingBlobs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x18e9cd11: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x18e9cd11
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstancingRoot: 'Boolean' in Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool InstancingRoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffscreenDecalTextureEntryCount: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: -1 in Havana.<br/>
		/// </remarks>
		int OffscreenDecalTextureEntryCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RememberStateOnStreamOut: 'Boolean' in Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: false in Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		bool RememberStateOnStreamOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegistryContainer: 'DataContainer' in MOHW, 'RegistryContainer' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		RegistryContainerUnion RegistryContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBookmarked: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool IsBookmarked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNxSubLevel: 'Boolean' in PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto, Talladega.<br/>
		/// Default: true in PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool IsNxSubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPs5SubLevel: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool IsPs5SubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAnySubLevel: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool IsAnySubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOsxSubLevel: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool IsOsxSubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsXb1SubLevel: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool IsXb1SubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsXbsxSubLevel: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool IsXbsxSubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsStadiaSubLevel: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool IsStadiaSubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPs4SubLevel: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool IsPs4SubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsIosSubLevel: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool IsIosSubLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
