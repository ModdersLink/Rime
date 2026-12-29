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
	/// VinylLayer, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IVinylLayer :
		IDataContainer
	{
		/// <remarks>
		/// Texture: 'TextureAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		ITextureAsset? Texture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Data: 'VinylLayerData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { UVScale: { x: 0.0, y: 0.0 }, EdgeOffset: 0.0, Name: "", AASize: 0.0, Effects: null } in NFS12.<br/>
		/// </remarks>
		IVinylLayerData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
