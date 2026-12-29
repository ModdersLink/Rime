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
	/// RoadAIEntityData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IRoadAIEntityData :
		IGameComponentEntityData
	{
		/// <remarks>
		/// RoadEdgesRoadGameplayTags: 'RoadEdgeRoadGameplayTags[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRoadEdgeRoadGameplayTags> RoadEdgesRoadGameplayTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Nodes: 'RoadNode2[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRoadNode2?> Nodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Intersections: 'RoadIntersection[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRoadIntersection?> Intersections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Edges: 'RoadEdge[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRoadEdge?> Edges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grid: 'SegmentGrid' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Roboto.<br/>
		/// Default: { X: null } in Beyond, Dingo_1.0.32.5, Excalibur, Roboto, { x: null } in Dingo.<br/>
		/// </remarks>
		ISegmentGrid Grid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelaxedNetwork: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur.<br/>
		/// </remarks>
		bool RelaxedNetwork
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
