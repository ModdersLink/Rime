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
	/// TeamTriggerFilterEntityData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ITeamTriggerFilterEntityData :
		ITriggerFilterEntityData
	{
		/// <remarks>
		/// TeamFilterData: 'TeamTriggerFilterData' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { TriggerForFriendly: false, TriggerForNeutral: false, TriggerForHostile: false } in PVZGW1, { FallbackTeam: 0, TriggerForFriendly: false, TriggerForNeutral: false, TriggerForHostile: false } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ITeamTriggerFilterData TeamFilterData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
