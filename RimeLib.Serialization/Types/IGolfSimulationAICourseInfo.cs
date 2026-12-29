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
	/// GolfSimulationAICourseInfo, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfSimulationAICourseInfo :
		IAsset
	{
		/// <remarks>
		/// HoleDifficulty: 'Float32[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<float> HoleDifficulty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CourseFitRatings: 'GolfCourseAttributes' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Power: 0.0, ApproachRecovery: 0.0, ShortGameControl: 0.0, ShortGameRecovery: 0.0, DrivingControl: 0.0, Putting: 0.0, ShortGameAccuracy: 0.0, DrivingAccuracy: 0.0, ApproachAccuracy: 0.0, ApproachControl: 0.0 } in Talladega.<br/>
		/// </remarks>
		IGolfCourseAttributes CourseFitRatings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
