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
	/// ClaimAllMissionRewardsRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IClaimAllMissionRewardsRequestData
	{
		/// <remarks>
		/// parameters: 'ClaimAllMissionRewardsQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { playthroughId: "", offset: 0, count: 0, includeDefinitions: false, includeMissions: false } in Contact.<br/>
		/// </remarks>
		IClaimAllMissionRewardsQueryParameters parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
