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
	/// AchievementUnlockCondition_HaveSchematics, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IAchievementUnlockCondition_HaveSchematics :
		IAchievementUnlockCondition
	{
		/// <remarks>
		/// Schematics: 'UpgradeItemData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IUpgradeItemData?> Schematics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
