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
	/// GridNode, declared in Genesis, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Genesis, ValueType in NFS12.<br/>
	/// </remarks>
	public interface IGridNode
	{
		/// <remarks>
		/// SectionSetId: 'UInt32' in Genesis, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, NFS12.<br/>
		/// Default: 0 in Genesis, NFS12.<br/>
		/// </remarks>
		uint SectionSetId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Location: 'Point2D' in Genesis, NFS12.<br/>
		/// Flags: Blittable in Genesis, none in NFS12.<br/>
		/// Default: { X: 0, Y: 0 } in Genesis, NFS12.<br/>
		/// </remarks>
		IPoint2D Location
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
