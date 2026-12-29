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
	/// PathfindingCustomMeshLinkBase, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IPathfindingCustomMeshLinkBase :
		IDataContainer
	{
		/// <remarks>
		/// LinkDat: 'LinkDat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ILinkDat? LinkDat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceEdge: 'PathfindingCustomMeshLinkEdge' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// </remarks>
		IPathfindingCustomMeshLinkEdge SourceEdge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
