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
	/// PamRewardSettings, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// Default of SystemSettings.Name: "PamRewards" in Pamplona.<br/>
	/// </remarks>
	public interface IPamRewardSettings :
		ISystemSettings
	{
		/// <remarks>
		/// RewardsData: 'PamRewardsData' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamRewardsData? RewardsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
