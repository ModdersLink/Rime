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
	/// EcsPrefabSpawnTagAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEcsPrefabSpawnTagAsset :
		IJointSelectionAndOffsetTagAsset
	{
		/// <remarks>
		/// Prefab: 'EcsPrefabAssetBase' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IEcsPrefabAssetBase? Prefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnedEcsEntity: 'AnimationEcsEntityHandleAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IAnimationEcsEntityHandleAsset? SpawnedEcsEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillSpawnedEntityOnExit: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool KillSpawnedEntityOnExit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnedEcsEntityHandle: 'EcsEntityHandle' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { State: 0 } in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IEcsEntityHandle SpawnedEcsEntityHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
