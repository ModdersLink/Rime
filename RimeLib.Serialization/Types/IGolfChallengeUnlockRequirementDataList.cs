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
	/// GolfChallengeUnlockRequirementDataList, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfChallengeUnlockRequirementDataList :
		IDataContainer
	{
		/// <remarks>
		/// Requirements: 'GolfChallengeUnlockRequirementData[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfChallengeUnlockRequirementData?> Requirements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
