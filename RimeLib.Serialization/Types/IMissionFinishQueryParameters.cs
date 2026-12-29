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
	/// MissionFinishQueryParameters, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IMissionFinishQueryParameters
	{
		/// <remarks>
		/// MissionReport: 'MissionReportDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DurationSec: 0, PercentComplete: 0, ExtractionState: "", Modifiers: null, MatchId: "", PlayerData: null, Version: 2 } in Contact.<br/>
		/// </remarks>
		IMissionReportDto MissionReport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameId: 'UInt64' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		ulong GameId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
