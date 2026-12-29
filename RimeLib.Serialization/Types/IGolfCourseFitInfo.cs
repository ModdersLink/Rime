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
	/// GolfCourseFitInfo, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfCourseFitInfo :
		IAsset
	{
		/// <remarks>
		/// CourseFitRatings: 'GolfCourseFitValueMap' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Entries: null } in Talladega.<br/>
		/// </remarks>
		IGolfCourseFitValueMap CourseFitRatings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoleDifficulty: 'GolfCourseFitValueMap' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Entries: null } in Talladega.<br/>
		/// </remarks>
		IGolfCourseFitValueMap HoleDifficulty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
