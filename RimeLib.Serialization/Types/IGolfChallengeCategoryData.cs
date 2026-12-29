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
	/// GolfChallengeCategoryData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfChallengeCategoryData :
		IGolfChallengeBaseData
	{
		/// <remarks>
		/// Sequences: 'GolfChallengeIdList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Challenges: null } in Talladega.<br/>
		/// </remarks>
		IGolfChallengeIdList Sequences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
