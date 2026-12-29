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
	/// FBPhysicsConvexHullData, declared in Incom, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom, Walrus, Class in PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IFBPhysicsConvexHullData :
		IDataContainer
	{
		/// <remarks>
		/// Positions: 'Vec3[]' in Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IVec3> Positions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndVertices: 'UInt32[]' in Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<uint> EndVertices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeCosines: 'Float32[]' in Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<float> EdgeCosines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextEdgeInFaces: 'UInt32[]' in Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<uint> NextEdgeInFaces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaneEquations: 'Vec4[]' in PVZGW3, Talladega.<br/>
		/// Flags: none in PVZGW3, Talladega.<br/>
		/// </remarks>
		IList<IVec4> PlaneEquations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextHalfEdgeInVertices: 'UInt32[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<uint> NextHalfEdgeInVertices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstHalfEdges: 'UInt32[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<uint> FirstHalfEdges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
