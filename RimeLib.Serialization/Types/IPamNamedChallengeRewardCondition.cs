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
	/// PamNamedChallengeRewardCondition, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamNamedChallengeRewardCondition :
		IPamStatsRewardCondition
	{
		/// <remarks>
		/// NamedChallenges: 'PamNamedChallengeData[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamNamedChallengeData?> NamedChallenges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
