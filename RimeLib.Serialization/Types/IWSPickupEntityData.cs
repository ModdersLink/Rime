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
	/// WSPickupEntityData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWSPickupEntityData :
		ISpatialEntityData
	{
		/// <summary>
		/// The type of WSPickupEntityData.IconMesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Incom, Walrus.<br/>
		/// IMeshAsset?: 'MeshAsset' from Whiteshark.<br/>
		/// </remarks>
		public union IconMeshUnion(IMeshBaseAsset?, IMeshAsset?);

		/// <summary>
		/// The type of WSPickupEntityData.FrameMesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Incom, Walrus.<br/>
		/// IMeshAsset?: 'MeshAsset' from Whiteshark.<br/>
		/// </remarks>
		public union FrameMeshUnion(IMeshBaseAsset?, IMeshAsset?);

		/// <remarks>
		/// IconMesh: 'MeshBaseAsset' in Incom, Walrus, 'MeshAsset' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IconMeshUnion IconMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrameMesh: 'MeshBaseAsset' in Incom, Walrus, 'MeshAsset' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		FrameMeshUnion FrameMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconRotationSpeed: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float IconRotationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrameRotationSpeed: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float FrameRotationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledTeam: 'TeamId' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		TeamId EnabledTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
