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
	/// UIVehicleVideo, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IUIVehicleVideo :
		IAsset
	{
		/// <remarks>
		/// RaceVehicleReferenceHash: 'BundleHash' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Hash: 0 } in Jupiter.<br/>
		/// </remarks>
		IBundleHash RaceVehicleReferenceHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleUnlockMovie: 'MovieTextureAsset' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IMovieTextureAsset? VehicleUnlockMovie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
