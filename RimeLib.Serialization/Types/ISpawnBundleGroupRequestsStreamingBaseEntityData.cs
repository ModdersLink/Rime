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
	/// SpawnBundleGroupRequestsStreamingBaseEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ISpawnBundleGroupRequestsStreamingBaseEntityData :
		IEntityData
	{
		/// <remarks>
		/// GroupRequests: 'SpawnBundleGroupRequest[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<ISpawnBundleGroupRequest?> GroupRequests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Collection: 'SpawnBundleGroupAssetCollection' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ISpawnBundleGroupAssetCollection? Collection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
