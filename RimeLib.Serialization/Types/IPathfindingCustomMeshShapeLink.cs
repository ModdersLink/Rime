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
	/// PathfindingCustomMeshShapeLink, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IPathfindingCustomMeshShapeLink :
		IPathfindingCustomMeshLinkBase
	{
		/// <remarks>
		/// DestEdge: 'PathfindingCustomMeshLinkEdge' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { EdgeEndRatio: 0.0, EdgeIndex: 0, EdgeStartRatio: 0.0 } in Beyond.<br/>
		/// </remarks>
		IPathfindingCustomMeshLinkEdge DestEdge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
