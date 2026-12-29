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
	/// GatheringNodePossibleSpawnPointData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IGatheringNodePossibleSpawnPointData :
		IAlternateSpawnEntityData
	{
		/// <remarks>
		/// GatheringNodePrefab: 'SpatialPrefabBlueprint' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISpatialPrefabBlueprint? GatheringNodePrefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GatheringNodeId: 'Guid' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in DAI.<br/>
		/// </remarks>
		Guid GatheringNodeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
