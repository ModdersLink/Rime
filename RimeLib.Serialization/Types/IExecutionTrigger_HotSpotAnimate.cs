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
	/// ExecutionTrigger_HotSpotAnimate, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ExecutionTrigger.ExecutionTriggerType: 12 in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IExecutionTrigger_HotSpotAnimate :
		IExecutionTrigger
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
	}
}
