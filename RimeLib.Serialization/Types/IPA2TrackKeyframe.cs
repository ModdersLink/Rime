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
	/// PA2TrackKeyframe, declared in Beyond, FC25, FC26, Glacier, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IPA2TrackKeyframe :
		ITimelineKeyframeData
	{
		/// <remarks>
		/// Target: 'PA2TrackTarget' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		IPA2TrackTarget? Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlanceTargetting: 'PA2TargetingOverrideChange' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: 3 in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		PA2TargetingOverrideChange GlanceTargetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'Float32' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: 0.0 in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		float Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapToTarget: 'Boolean' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		bool SnapToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Controller: 'DataContainer' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDataContainer? Controller
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Speed: 'DataContainer' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDataContainer? Speed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HACK_DisableAutoSnap: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool HACK_DisableAutoSnap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
