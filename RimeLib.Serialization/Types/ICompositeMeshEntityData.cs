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
	/// CompositeMeshEntityData, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface ICompositeMeshEntityData :
		ISpatialEntityData
	{
		/// <summary>
		/// The type of CompositeMeshEntityData.Mesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ICompositeMeshAsset?: 'CompositeMeshAsset' from NFS12, Venice.<br/>
		/// </remarks>
		public union MeshUnion(IDataContainer?, ICompositeMeshAsset?);

		/// <remarks>
		/// Mesh: 'DataContainer' in MOHW, 'CompositeMeshAsset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		MeshUnion Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
