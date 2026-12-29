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
	/// PhysicsTriangleArrayData, declared in Incom, PVZGW3, Roboto, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IPhysicsTriangleArrayData :
		IDataContainer
	{
		/// <remarks>
		/// Triangles: 'PhysicsTriangle[]' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IList<IPhysicsTriangle> Triangles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
