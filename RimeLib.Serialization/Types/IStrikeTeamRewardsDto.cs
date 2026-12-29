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
	/// StrikeTeamRewardsDto, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IStrikeTeamRewardsDto :
		IDataContainer
	{
		/// <remarks>
		/// team: 'StrikeTeamDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IStrikeTeamDto? team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// traitsAcquired: 'StrikeTeamTraitDto[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IStrikeTeamTraitDto> traitsAcquired
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activityResponse: 'UserActivityResponseDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IUserActivityResponseDto? activityResponse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// missionSuccessful: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool missionSuccessful
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
