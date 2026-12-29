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
	/// ListenTrigger_ObjectiveTrackerObjectiveListComplete, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 72 in Madden26.<br/>
	/// Default of ListenTrigger.ShouldDisableAfterSuccess: true in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_ObjectiveTrackerObjectiveListComplete :
		IListenTrigger
	{
		/// <remarks>
		/// TrackedObjectiveIndices: 'UInt32[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<uint> TrackedObjectiveIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
