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
	/// NFSIntersectionMaterialMappingData, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSIntersectionMaterialMappingData :
		IGameObjectData
	{
		/// <summary>
		/// The type of NFSIntersectionMaterialMappingData.CollisionMaterialPair, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMaterialDecl: 'MaterialDecl' from Genesis, Jupiter.<br/>
		/// IMaterialContainerPair?: 'MaterialContainerPair' from NFS12.<br/>
		/// </remarks>
		public union CollisionMaterialPairUnion(IMaterialDecl, IMaterialContainerPair?);

		/// <remarks>
		/// LaneData: 'NFSRoadTransitionLaneData' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		INFSRoadTransitionLaneData? LaneData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaneMask: 'Int32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 40 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		int LaneMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlanarUVMap: 'NFSRoadPlanarUVMapData' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		INFSRoadPlanarUVMapData? PlanarUVMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionMaterialPair: 'MaterialDecl' in Genesis, Jupiter, 'MaterialContainerPair' in NFS12.<br/>
		/// Flags: Blittable in Genesis, Jupiter, none in NFS12.<br/>
		/// Default: { Packed: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		CollisionMaterialPairUnion CollisionMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: false in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
