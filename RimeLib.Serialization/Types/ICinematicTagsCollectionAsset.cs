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
	/// CinematicTagsCollectionAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ICinematicTagsCollectionAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// CinematicTags: 'CinematicTagsSelection' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { InternalCinematicTags: null } in Glacier.<br/>
		/// </remarks>
		ICinematicTagsSelection CinematicTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
