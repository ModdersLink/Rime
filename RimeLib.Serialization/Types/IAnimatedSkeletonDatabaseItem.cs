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
	/// AnimatedSkeletonDatabaseItem, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IAnimatedSkeletonDatabaseItem
	{
		/// <summary>
		/// The type of AnimatedSkeletonDatabaseItem.Asset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISkeletonAsset?: 'SkeletonAsset' from NFS12, Venice.<br/>
		/// </remarks>
		public union AssetUnion(IDataContainer?, ISkeletonAsset?);

		/// <summary>
		/// The type of AnimatedSkeletonDatabaseItem.SoldierCollision, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISkeletonCollisionData?: 'SkeletonCollisionData' from NFS12, Venice.<br/>
		/// </remarks>
		public union SoldierCollisionUnion(IDataContainer?, ISkeletonCollisionData?);

		/// <summary>
		/// The type of AnimatedSkeletonDatabaseItem.RagdollCollision, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISkeletonCollisionData?: 'SkeletonCollisionData' from NFS12, Venice.<br/>
		/// </remarks>
		public union RagdollCollisionUnion(IDataContainer?, ISkeletonCollisionData?);

		/// <summary>
		/// The type of AnimatedSkeletonDatabaseItem.Ragdoll, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IRagdollAsset?: 'RagdollAsset' from NFS12, Venice.<br/>
		/// </remarks>
		public union RagdollUnion(IDataContainer?, IRagdollAsset?);

		/// <remarks>
		/// Asset: 'DataContainer' in MOHW, 'SkeletonAsset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		AssetUnion Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Names: 'Int32[]' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		IList<int> Names
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierCollision: 'DataContainer' in MOHW, 'SkeletonCollisionData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		SoldierCollisionUnion SoldierCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RagdollCollision: 'DataContainer' in MOHW, 'SkeletonCollisionData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		RagdollCollisionUnion RagdollCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ragdoll: 'DataContainer' in MOHW, 'RagdollAsset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		RagdollUnion Ragdoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialBones: 'CString[]' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		IList<string> SpecialBones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HipBone: 'CString' in MOHW, NFS12, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: "" in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		string HipBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadBone: 'CString' in MOHW, NFS12, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: "" in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		string HeadBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
