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
	/// Lane, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ILane :
		IDataContainer
	{
		/// <remarks>
		/// End: 'RoadNode' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IRoadNode? End
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transitions: 'LaneTransition[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<ILaneTransition?> Transitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Segments: 'LaneSegment[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<ILaneSegment?> Segments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Start: 'RoadNode' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IRoadNode? Start
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoadLayer: 'RoadLayer' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 1 in Excalibur, Roboto.<br/>
		/// </remarks>
		RoadLayer RoadLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ID: 'UInt32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		uint ID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoadLaneDirection: 'RoadLaneDirection' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		RoadLaneDirection RoadLaneDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Distance: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaneDirection: 'LaneDirection' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		LaneDirection LaneDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaneLayer: 'LaneLayer' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 1 in Genesis.<br/>
		/// </remarks>
		LaneLayer LaneLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
