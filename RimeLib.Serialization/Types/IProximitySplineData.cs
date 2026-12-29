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
	/// ProximitySplineData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur.<br/>
	/// </remarks>
	public interface IProximitySplineData
	{
		/// <remarks>
		/// ProximitySplineBeziers: 'BezierArray' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Beziers: null } in Excalibur.<br/>
		/// </remarks>
		IBezierArray ProximitySplineBeziers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximitySplineProperties: 'ProximitySplineProperties' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { ProximityRadiusOverride: 0.0, IsInstantScorer: false, IncludeRoundedEnds: false, ScoreOnLeft: true, ScoreOnRight: true } in Excalibur.<br/>
		/// </remarks>
		IProximitySplineProperties ProximitySplineProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
