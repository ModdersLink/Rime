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
	/// Minimap2DTextureAsset, declared in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IMinimap2DTextureAsset :
		IAsset
	{
		/// <remarks>
		/// Tiles: 'Minimap2DTile[]' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IMinimap2DTile> Tiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImageDataURLChunk: 'Guid' in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		Guid ImageDataURLChunk
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImageDataURLChunkSize: 'UInt32' in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint ImageDataURLChunkSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootTileIndex: 'Int32' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: -1 in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		int RootTileIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputSize: 'UInt32' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint OutputSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureTileSize: 'UInt32' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint TextureTileSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowestTileResolution: 'UInt32' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint LowestTileResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipMips: 'UInt32' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint SkipMips
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowDetailSkipMips: 'UInt32' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint LowDetailSkipMips
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMipMappedStaticTile: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool UseMipMappedStaticTile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDetailVolumes: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool HasDetailVolumes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
