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
	/// SpawnBundleGroupAssetCollection, declared in Contact, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Walrus.<br/>
	/// </remarks>
	public interface ISpawnBundleGroupAssetCollection :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SpawnBundleGroups: 'SpawnBundleGroupAsset[]' in Contact, Walrus.<br/>
		/// Flags: none in Contact, Walrus.<br/>
		/// </remarks>
		IList<ISpawnBundleGroupAsset?> SpawnBundleGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
