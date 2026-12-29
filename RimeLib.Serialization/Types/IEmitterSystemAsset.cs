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
	/// EmitterSystemAsset, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IEmitterSystemAsset :
		IAsset
	{
		/// <summary>
		/// The type of EmitterSystemAsset.BaseAtlasTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ITextureAsset?: 'TextureAsset' from NFS12, Venice.<br/>
		/// </remarks>
		public union BaseAtlasTextureUnion(IDataContainer?, ITextureAsset?);

		/// <summary>
		/// The type of EmitterSystemAsset.NormalAtlasTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ITextureAsset?: 'TextureAsset' from NFS12, Venice.<br/>
		/// </remarks>
		public union NormalAtlasTextureUnion(IDataContainer?, ITextureAsset?);

		/// <remarks>
		/// TextureInfos: 'EmitterTextureAtlasInfo[]' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		IList<IEmitterTextureAtlasInfo> TextureInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseAtlasTexture: 'DataContainer' in MOHW, 'TextureAsset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		BaseAtlasTextureUnion BaseAtlasTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalAtlasTexture: 'DataContainer' in MOHW, 'TextureAsset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		NormalAtlasTextureUnion NormalAtlasTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
