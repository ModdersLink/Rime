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
	/// MissionStartRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IMissionStartRequestData
	{
		/// <remarks>
		/// Parameters: 'MissionStartQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { MatchId: 0, LiveMissionName: "", StartMissionModifiers: { modifiers: null } } in Contact.<br/>
		/// </remarks>
		IMissionStartQueryParameters Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
