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
	/// ListenTrigger_ObjectiveTrackerObjectiveDisabled, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 69 in Madden26.<br/>
	/// Default of ListenTrigger.ShouldDisableAfterSuccess: true in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_ObjectiveTrackerObjectiveDisabled :
		IListenTrigger
	{
		/// <remarks>
		/// IndexMethod: 'MiniGameObjectiveTrackerIndexMethodEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		MiniGameObjectiveTrackerIndexMethodEnum IndexMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectiveIndex: 'UInt32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		uint ObjectiveIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
