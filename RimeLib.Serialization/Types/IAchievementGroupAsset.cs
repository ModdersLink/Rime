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
	/// AchievementGroupAsset, declared in Beyond, Incom, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IAchievementGroupAsset :
		IDataContainer,
		IAsset
	{
		/// <remarks>
		/// Achievements: 'Achievement[]' in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// </remarks>
		IList<IAchievement?> Achievements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
