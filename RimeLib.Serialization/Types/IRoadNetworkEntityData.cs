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
	/// RoadNetworkEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IRoadNetworkEntityData :
		IGameComponentEntityData
	{
		/// <remarks>
		/// RoadNodes: 'RoadNode[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IRoadNode?> RoadNodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoadLanes: 'Lane[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<ILane?> RoadLanes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grid: 'LaneSegmentGrid' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { X: null } in Genesis.<br/>
		/// </remarks>
		ILaneSegmentGrid Grid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
