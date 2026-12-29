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
	/// GolfLevelMaterialOverrideData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfLevelMaterialOverrideData :
		IEntityData
	{
		/// <remarks>
		/// Overrides: 'MaterialPropertyGolfPhysicsData[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IMaterialPropertyGolfPhysicsData?> Overrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentCourseConditions: 'CourseConditionsData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { FirstCutLength: 0, CourseConditions: 0, RoughFirmness: 0, FringeFirmness: 0, FairwayFirmness: 0, GreenSpeed: 0, RoughLength: 0, GreenFirmness: 0, FairwaySpeed: 0, FirstCutFirmness: 0, FringeSpeed: 0 } in Talladega.<br/>
		/// </remarks>
		ICourseConditionsData CurrentCourseConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
