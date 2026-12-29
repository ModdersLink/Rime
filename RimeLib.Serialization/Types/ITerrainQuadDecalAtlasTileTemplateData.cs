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
	/// TerrainQuadDecalAtlasTileTemplateData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ITerrainQuadDecalAtlasTileTemplateData :
		IAsset
	{
		/// <remarks>
		/// AtlasTile: 'TerrainQuadDecalAtlasTile' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in NFS12, Venice.<br/>
		/// Default: { TileCountX: 1, TileIndexX: 0, TileIndexY: 0, TileCountY: 1, FlipY: false, FlipX: false } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { TileIndexX: 0, TileIndexY: 0, TileCountX: 1, TileCountY: 1, FlipX: false, FlipY: false } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { _field_0xc9fd5dee: 1, _field_0x35917b83: 0, _field_0x65bb75d5: 1, _field_0x474826e2: 0, _field_0x6ab0fb3f: false, _field_0x37b83893: false } in Dingo, { TileCountX: 1, TileCountY: 1, TileIndexX: 0, TileIndexY: 0, FlipX: false, FlipY: false } in Dingo_1.0.32.5, { TileIndexX: 0, TileCountY: 1, TileIndexY: 0, TileCountX: 1, FlipY: false, FlipX: false } in Glacier, { TileCountX: 1, TileIndexY: 0, TileCountY: 1, TileIndexX: 0, FlipY: false, FlipX: false } in Morrison, { TileIndexX: 0, TileIndexY: 0, TileCountY: 1, TileCountX: 1, FlipX: false, FlipY: false } in PVZGW3, { TileCountY: 1, TileIndexY: 0, TileCountX: 1, TileIndexX: 0, FlipY: false, FlipX: false } in Roboto.<br/>
		/// </remarks>
		ITerrainQuadDecalAtlasTile AtlasTile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
