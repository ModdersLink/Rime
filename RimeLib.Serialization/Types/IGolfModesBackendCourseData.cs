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
	/// GolfModesBackendCourseData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfModesBackendCourseData :
		IAsset
	{
		/// <remarks>
		/// CoursesPar: 'GolfCourseDataWrapper[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfCourseDataWrapper> CoursesPar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CourseList: 'CourseListAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		ICourseListAsset? CourseList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
