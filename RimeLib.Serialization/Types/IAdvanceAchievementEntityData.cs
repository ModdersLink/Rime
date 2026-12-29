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
	/// AdvanceAchievementEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IAdvanceAchievementEntityData :
		IEntityData
	{
		/// <remarks>
		/// PlayerSelection: 'AdvanceAchievementPlayerSelection' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		AdvanceAchievementPlayerSelection PlayerSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AchievementStatCategory: 'StatsCategoryBaseData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStatsCategoryBaseData? AchievementStatCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
