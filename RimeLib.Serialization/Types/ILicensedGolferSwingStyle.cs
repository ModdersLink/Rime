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
	/// LicensedGolferSwingStyle, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface ILicensedGolferSwingStyle :
		IAsset
	{
		/// <remarks>
		/// SwingStyle: 'OfflineGolferSwingStyle' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { CourseManagementRating: 0, SwingTempo: 0, Handedness: 1, ShotTrajectory: 0, ShotShape: 0.0, IsGloveOnWhenPutting: false } in Talladega.<br/>
		/// </remarks>
		IOfflineGolferSwingStyle SwingStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
