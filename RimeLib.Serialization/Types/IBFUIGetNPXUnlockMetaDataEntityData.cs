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
	/// BFUIGetNPXUnlockMetaDataEntityData, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska.<br/>
	/// </remarks>
	public interface IBFUIGetNPXUnlockMetaDataEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0 in Tunguska.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unlock: 'BFUIUnlockObject' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IBFUIUnlockObject? Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NPXVideos: 'MovieTextureAsset[]' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IList<IMovieTextureAsset?> NPXVideos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
