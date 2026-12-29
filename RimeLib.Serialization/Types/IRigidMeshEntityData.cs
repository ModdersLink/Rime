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
	/// RigidMeshEntityData, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IRigidMeshEntityData :
		ISpatialEntityData
	{
		/// <summary>
		/// The type of RigidMeshEntityData.Mesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IRigidMeshAsset?: 'RigidMeshAsset' from NFS12, Venice.<br/>
		/// </remarks>
		public union MeshUnion(IDataContainer?, IRigidMeshAsset?);

		/// <remarks>
		/// Mesh: 'DataContainer' in MOHW, 'RigidMeshAsset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		MeshUnion Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
