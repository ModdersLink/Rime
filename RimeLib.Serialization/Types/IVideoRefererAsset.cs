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
	/// VideoRefererAsset, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IVideoRefererAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of VideoRefererAsset.MovieAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMovieTextureAsset?: 'MovieTextureAsset' from Genesis.<br/>
		/// IMovieTextureBaseAsset?: 'MovieTextureBaseAsset' from Roboto.<br/>
		/// </remarks>
		public union MovieAssetUnion(IMovieTextureAsset?, IMovieTextureBaseAsset?);

		/// <remarks>
		/// MovieAsset: 'MovieTextureAsset' in Genesis, 'MovieTextureBaseAsset' in Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		MovieAssetUnion MovieAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
