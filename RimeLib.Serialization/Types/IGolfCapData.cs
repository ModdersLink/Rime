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
	/// GolfCapData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfCapData :
		IUIButtonData
	{
		/// <remarks>
		/// ApparelLoadouts: 'GolfCapApparelLoadoutData[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfCapApparelLoadoutData?> ApparelLoadouts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapMarketplaceId: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string CapMarketplaceId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppearanceLoadout: 'GolfCapAppearanceLoadoutData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfCapAppearanceLoadoutData? AppearanceLoadout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GearLoadouts: 'GolfCapGearLoadoutData[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfCapGearLoadoutData?> GearLoadouts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bio: 'GolfCapBioData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfCapBioData? Bio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveApparelLoadout: 'GolfCapApparelLoadoutData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfCapApparelLoadoutData? ActiveApparelLoadout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveGearLoadout: 'GolfCapGearLoadoutData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfCapGearLoadoutData? ActiveGearLoadout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapRatings: 'OfflineGolferRatings' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Power: 0, ApproachControl: 0, ShortGameRecovery: 0, ShortGameControl: 0, DrivingControl: 0, Putting: 0, ShortGameAccuracy: 0, DrivingAccuracy: 0, ApproachAccuracy: 0, ApproachRecovery: 0 } in Talladega.<br/>
		/// </remarks>
		IOfflineGolferRatings CapRatings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapSwingStyle: 'OfflineGolferSwingStyle' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { CourseManagementRating: 0, SwingTempo: 0, Handedness: 1, ShotTrajectory: 0, ShotShape: 0.0, IsGloveOnWhenPutting: false } in Talladega.<br/>
		/// </remarks>
		IOfflineGolferSwingStyle CapSwingStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gender: 'GolferGender' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: -1 in Talladega.<br/>
		/// </remarks>
		GolferGender Gender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveGearLoadoutIndex: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int ActiveGearLoadoutIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveApparelLoadoutIndex: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int ActiveApparelLoadoutIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
