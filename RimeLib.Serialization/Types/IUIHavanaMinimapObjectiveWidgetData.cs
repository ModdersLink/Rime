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
	/// UIHavanaMinimapObjectiveWidgetData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IUIHavanaMinimapObjectiveWidgetData :
		IUIWidgetEntityData
	{
		/// <remarks>
		/// SheenTextureId: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "sheen_gradient" in Havana.<br/>
		/// </remarks>
		string SheenTextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SheenDuration: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.5 in Havana.<br/>
		/// </remarks>
		float SheenDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BigObjectiveData: 'UIHavanaBigObjectiveDisplayData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { FadeInDuration: 0.25, ShowDuration: 2.5, MoveDuration: 0.25, FadeOutDuration: 0.0625, CompletedSid: "ID_M_OBJECTIVE_COMPLETE", FailedSid: "ID_M_OBJECTIVE_FAILED", AnnounceCompletion: false } in Havana.<br/>
		/// </remarks>
		IUIHavanaBigObjectiveDisplayData BigObjectiveData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BigObjectiveDisplayEnabled: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool BigObjectiveDisplayEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoRefreshObjectives: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool AutoRefreshObjectives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
