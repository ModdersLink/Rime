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
	/// UITiledTextureAsset, declared in Excalibur, Genesis, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IUITiledTextureAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Tiles: 'Tile[]' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		IList<ITile> Tiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MipLevelInfos: 'TiledTextureMipLevelInfo[]' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		IList<ITiledTextureMipLevelInfo> MipLevelInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileSize: 'UInt32' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto, 512 in Morrison.<br/>
		/// </remarks>
		uint TileSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullTextureSize: 'UInt32' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		uint FullTextureSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowestMipLevel: 'UInt32' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		uint LowestMipLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighestMipLevel: 'UInt32' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		uint HighestMipLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamHighestMipLevel: 'Boolean' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Morrison, Roboto.<br/>
		/// Default: true in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		bool StreamHighestMipLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamOnDemandHighestMipLevel: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool StreamOnDemandHighestMipLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
