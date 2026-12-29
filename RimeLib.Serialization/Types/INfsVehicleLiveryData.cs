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
	/// NfsVehicleLiveryData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface INfsVehicleLiveryData :
		INfsVehicleObjectData
	{
		/// <remarks>
		/// SoundEffect: 'SoundAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		ISoundAsset? SoundEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowLodSoundEffect: 'SoundAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		ISoundAsset? LowLodSoundEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PaintInstanceData: 'NfsVehiclePaintInstanceData[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<INfsVehiclePaintInstanceData> PaintInstanceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VinylTexture: 'TextureAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		ITextureAsset? VinylTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
