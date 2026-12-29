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
	/// DragLaneData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur.<br/>
	/// </remarks>
	public interface IDragLaneData
	{
		/// <remarks>
		/// DragLaneBeziers: 'BezierArray' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Beziers: null } in Excalibur.<br/>
		/// </remarks>
		IBezierArray DragLaneBeziers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaneId: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: -1 in Excalibur.<br/>
		/// </remarks>
		int LaneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Properties: 'DragSplineProperties' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { LaneRadius: 5.0 } in Excalibur.<br/>
		/// </remarks>
		IDragSplineProperties Properties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
