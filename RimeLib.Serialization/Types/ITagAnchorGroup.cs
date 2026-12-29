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
	/// TagAnchorGroup, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface ITagAnchorGroup
	{
		/// <remarks>
		/// Bounds: 'Vec4' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Beyond, Morrison, { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec4 Bounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorTag: 'UInt64' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		ulong AnchorTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformIds: 'UInt64[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<ulong> TransformIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollectionTransformIds: 'UInt64[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<ulong> CollectionTransformIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
