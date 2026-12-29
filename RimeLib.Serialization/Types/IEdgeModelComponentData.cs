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
	/// EdgeModelComponentData, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IEdgeModelComponentData :
		IGameComponentData,
		IDestructionEdgeModelComponentData
	{
		/// <remarks>
		/// RigidBodies: 'RigidBodyData[]' in Casablanca, Contact, Incom, PVZGW3, Pamplona, Roboto, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Contact, Incom, PVZGW3, Pamplona, Roboto, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<IRigidBodyData?> RigidBodies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigidMeshes: 'RigidMeshAsset[]' in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IRigidMeshAsset?> RigidMeshes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceTransforms: 'LinearTransform[]' in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IList<ILinearTransform> InstanceTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightMapUVs: 'Vec4[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<IVec4> LightMapUVs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshInstanceRanges: 'UInt16[]' in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IList<ushort> MeshInstanceRanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectionInstanceLookupTable: 'UInt16[]' in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IList<ushort> ConnectionInstanceLookupTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Connections: 'EdgeModelConnectionInfo[]' in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IList<IEdgeModelConnectionInfo> Connections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartConnectionRanges: 'UInt16[]' in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: none in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IList<ushort> PartConnectionRanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddToSpatialQueryManager: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool AddToSpatialQueryManager
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeModelsData: 'EdgeModelsBaseData' in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: none in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IEdgeModelsBaseData? EdgeModelsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxInstanceCount: 'UInt32' in DAI, Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 0 in DAI, Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		uint MaxInstanceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
