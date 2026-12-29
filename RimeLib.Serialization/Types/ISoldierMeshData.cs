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
	/// SoldierMeshData, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface ISoldierMeshData
	{
		/// <summary>
		/// The type of SoldierMeshData.Mesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISkinnedMeshAsset?: 'SkinnedMeshAsset' from NFS12, Venice.<br/>
		/// </remarks>
		public union MeshUnion(IDataContainer?, ISkinnedMeshAsset?);

		/// <summary>
		/// The type of SoldierMeshData.MeshBlueprint, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IObjectBlueprint?: 'ObjectBlueprint' from NFS12, Venice.<br/>
		/// </remarks>
		public union MeshBlueprintUnion(IDataContainer?, IObjectBlueprint?);

		/// <remarks>
		/// Mesh: 'DataContainer' in MOHW, 'SkinnedMeshAsset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		MeshUnion Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshBlueprint: 'DataContainer' in MOHW, 'ObjectBlueprint' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		MeshBlueprintUnion MeshBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomGroup: 'Int32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: -1 in NFS12, Venice.<br/>
		/// </remarks>
		int RandomGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
