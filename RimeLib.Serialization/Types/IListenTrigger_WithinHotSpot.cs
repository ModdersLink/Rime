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
	/// ListenTrigger_WithinHotSpot, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.PlayerOwner: 0 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerSide: 0 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerIndex: -1 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_WithinHotSpot :
		IListenTrigger
	{
		/// <remarks>
		/// AnimateSettings: 'HotSpotAnimateSettings' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { NewText: "", ColorInterpolationType: 0, ColorTransitionTime: 0.0, NewColor: { red: 255, green: 255, blue: 255, alpha: 255 }, ChangeHotSpotText: false, ChangeTextColor: false, PlaySchematicsTimelineAnimation: false, ChangeHotSpotColor: true } in Madden25, Madden26.<br/>
		/// </remarks>
		IHotSpotAnimateSettings AnimateSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HotSpotNames: 'CString[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<string> HotSpotNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckWithinHotSpot: 'WithinHotSpotListenTriggerModeEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		WithinHotSpotListenTriggerModeEnum CheckWithinHotSpot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HotSpotPlayerController: 'TeamControlEnum' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		TeamControlEnum HotSpotPlayerController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HotSpotPlayerSide: 'Side' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		Side HotSpotPlayerSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HotSpotPlayerIndexes: 'PlayerIndexEnum' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: -1 in Madden25.<br/>
		/// </remarks>
		PlayerIndexEnum HotSpotPlayerIndexes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyAnimationOnSuccess: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool ApplyAnimationOnSuccess
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
