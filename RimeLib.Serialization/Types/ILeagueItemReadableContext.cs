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
	/// LeagueItemReadableContext, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ILeagueItemReadableContext :
		IBindrReadonlyContextData
	{
		/// <remarks>
		/// CommunityChallenge: 'LeagueChallenge' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { TrackedActions: null, ChallengeState: 0 } in Excalibur.<br/>
		/// </remarks>
		ILeagueChallenge CommunityChallenge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Challenges: 'LeagueChallenge[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ILeagueChallenge> Challenges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveChallengeIdx: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: -1 in Excalibur.<br/>
		/// </remarks>
		int ActiveChallengeIdx
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommunityChallengeCompleted: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool CommunityChallengeCompleted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengesCompleted: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool ChallengesCompleted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
