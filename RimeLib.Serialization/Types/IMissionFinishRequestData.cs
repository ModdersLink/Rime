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
	/// MissionFinishRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IMissionFinishRequestData
	{
		/// <remarks>
		/// Parameters: 'MissionFinishQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { MissionReport: { DurationSec: 0, PercentComplete: 0, ExtractionState: "", Modifiers: null, MatchId: "", PlayerData: null, Version: 2 }, GameId: 0 } in Contact.<br/>
		/// </remarks>
		IMissionFinishQueryParameters Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LiveMissionName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string LiveMissionName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
