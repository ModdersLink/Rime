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
	/// UpdateMissionTeamRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IUpdateMissionTeamRequestData
	{
		/// <remarks>
		/// parameters: 'UpdateMissionTeamQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { playthroughId: "" } in Contact.<br/>
		/// </remarks>
		IUpdateMissionTeamQueryParameters parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// payload: 'MissionTeamDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMissionTeamDto? payload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
