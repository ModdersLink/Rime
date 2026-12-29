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
	/// BeyondTrackedAchievementList, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondTrackedAchievementList :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Achievements: 'BeyondAchievement[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IBeyondAchievement> Achievements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
