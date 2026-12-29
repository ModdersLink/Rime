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
	/// ZoneStreamerEntityData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IZoneStreamerEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// Info: 'ZoneStreamerInfo' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Default: { RegionColours: null, BundleParents: null, GridResource: null, EmptyBundles: null, BundleNames: null, TerrainTilesPerZone: null, SubLevelPath: "", ZoneInfos: null, RadiosityNames: null } in Beyond, Kingston, { GridResource: null, SubLevelPath: "", ZoneInfos: null, BundleParents: null, BundleNames: null } in Casablanca, Contact, DAI, Genesis, PVZGW2, Tunguska, { TerrainTilesPerZone: null, _field_0x9f1ae4c4: null, _field_0xb75876a5: null, GridResource: null, _field_0xeda0ba97: null, ZoneInfos: null, _field_0x407d308e: null, _field_0x27672523: null, SubLevelPath: "", RegionColours: null, StreamerAssetGuid: "00000000-0000-0000-0000-000000000000", _field_0x68a33fe4: false } in Dingo, { BundleNames: null, EmptyBundles: null, GridResource: null, TerrainTilesPerZone: null, RadiosityNames: null, RegionColours: null, BundleParents: null, SubLevelPath: "", ZoneInfos: null, AltNeighbourSetNames: null, StreamerAssetGuid: "00000000-0000-0000-0000-000000000000", _field_0xbac6fafc: false } in Dingo_1.0.32.5, { GridResource: null, BundleNames: null, TerrainTilesPerZone: null, RegionColours: null, ZoneInfos: null, EmptyBundles: null, SubLevelPath: "", BundleParents: null, RadiosityNames: null, InvertedVistaNeighbourset: false } in Excalibur, { SubLevelPath: "", BundleParents: null, RegionColours: null, GridResource: null, TerrainTilesPerZone: null, RadiosityNames: null, AltNeighbourSetNames: null, ZoneInfos: null, EmptyBundles: null, BundleNames: null, StreamerAssetGuid: "00000000-0000-0000-0000-000000000000" } in Glacier, { GridResource: null, ZoneInfos: null, BundleParents: null, BundleNames: null, SubLevelPath: "" } in Incom, Walrus, { RegionColours: null, TerrainTilesPerZone: null, EmptyBundles: null, BundleNames: null, SubLevelPath: "", BundleParents: null, ZoneInfos: null, RadiosityNames: null, GridResource: null } in Morrison, { GridResource: null, SubLevelPath: "", ZoneInfos: null, BundleParents: null, BundleNames: null, RegionSuperbundles: null } in Pamplona, { RadiosityNames: null, ZoneInfos: null, BundleNames: null, BundleParents: null, GridResource: null, SubLevelPath: "", InvertedVistaNeighbourset: false } in Roboto.<br/>
		/// </remarks>
		IZoneStreamerInfo Info
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamerName: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		string StreamerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventPrefix: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "SelectRadiosity_" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		string EventPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientSideOnly: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Tunguska, Walrus.<br/>
		/// </remarks>
		bool ClientSideOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadCurrentZone: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW2, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW2, Talladega, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW2.<br/>
		/// </remarks>
		bool LoadCurrentZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDefaultFocus: 'Boolean' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Incom, Kingston, Morrison, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Incom, Kingston, PVZGW2, Pamplona, Roboto, Tunguska, Walrus, false in Morrison.<br/>
		/// </remarks>
		bool EnableDefaultFocus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundlePriority: 'UInt8' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW2, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW2, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW2.<br/>
		/// </remarks>
		byte BundlePriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlacklistedObjectTypes: 'CString[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<string> BlacklistedObjectTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlacklistedBlueprintTypes: 'CString[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<string> BlacklistedBlueprintTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreOrigin: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool IgnoreOrigin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HysteresisScale: 'Float32' in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, Excalibur, Glacier.<br/>
		/// </remarks>
		float HysteresisScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf90b8b56: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xf90b8b56
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoEnable: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool AutoEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xce16dc71: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0xce16dc71
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1ba0edb1: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x1ba0edb1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x798e8ec3: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x798e8ec3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreloadOnDedicatedServer: 'Boolean' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool PreloadOnDedicatedServer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Terrain: 'TerrainData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ITerrainData? Terrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
