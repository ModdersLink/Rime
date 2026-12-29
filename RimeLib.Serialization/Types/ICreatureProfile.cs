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
	/// CreatureProfile, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ICreatureProfile :
		ICreatureProfileBase
	{
		/// <remarks>
		/// BalanceOverride: 'BalanceCustomizations' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Loot: null, MinLevelOverride: -1.0, MaxLevelOverride: -1.0, RankOverride: -1.0, StatModifiers: null } in DAI.<br/>
		/// </remarks>
		IBalanceCustomizations BalanceOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppearanceOverride: 'CreatureAppearanceCustomizations[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ICreatureAppearanceCustomizations> AppearanceOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
