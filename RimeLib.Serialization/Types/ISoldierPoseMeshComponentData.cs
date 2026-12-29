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
	/// SoldierPoseMeshComponentData, declared in Casablanca, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface ISoldierPoseMeshComponentData :
		IGameComponentData
	{
		/// <summary>
		/// The type of SoldierPoseMeshComponentData.StandMesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMeshAsset?: 'MeshAsset' from Casablanca, Tunguska.<br/>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Kingston.<br/>
		/// </remarks>
		public union StandMeshUnion(IMeshAsset?, IMeshBaseAsset?);

		/// <summary>
		/// The type of SoldierPoseMeshComponentData.CrouchMesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMeshAsset?: 'MeshAsset' from Casablanca, Tunguska.<br/>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Kingston.<br/>
		/// </remarks>
		public union CrouchMeshUnion(IMeshAsset?, IMeshBaseAsset?);

		/// <summary>
		/// The type of SoldierPoseMeshComponentData.ProneMesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMeshAsset?: 'MeshAsset' from Casablanca, Tunguska.<br/>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Kingston.<br/>
		/// </remarks>
		public union ProneMeshUnion(IMeshAsset?, IMeshBaseAsset?);

		/// <summary>
		/// The type of SoldierPoseMeshComponentData.ParachuteMesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMeshAsset?: 'MeshAsset' from Casablanca.<br/>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Kingston.<br/>
		/// </remarks>
		public union ParachuteMeshUnion(IMeshAsset?, IMeshBaseAsset?);

		/// <remarks>
		/// StandMesh: 'MeshAsset' in Casablanca, Tunguska, 'MeshBaseAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		StandMeshUnion StandMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrouchMesh: 'MeshAsset' in Casablanca, Tunguska, 'MeshBaseAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		CrouchMeshUnion CrouchMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneMesh: 'MeshAsset' in Casablanca, Tunguska, 'MeshBaseAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		ProneMeshUnion ProneMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParachuteMesh: 'MeshAsset' in Casablanca, 'MeshBaseAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ParachuteMeshUnion ParachuteMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
