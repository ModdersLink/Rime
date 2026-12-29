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
	/// DimensionRange, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IDimensionRange
	{
		/// <remarks>
		/// Range: 'Vec2' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: 105.0, y: 68.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec2 Range
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RangeBuffer: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 5.0 in FC25, FC26.<br/>
		/// </remarks>
		float RangeBuffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
