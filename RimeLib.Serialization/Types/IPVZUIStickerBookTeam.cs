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
	/// PVZUIStickerBookTeam, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZUIStickerBookTeam
	{
		/// <remarks>
		/// TeamStats: 'PVZUIDisplayStat[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<IPVZUIDisplayStat> TeamStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Summons: 'PVZUIStickerBookSummonGroup[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<IPVZUIStickerBookSummonGroup> Summons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommanderAbilities: 'PVZUIStickerBookCommanderAbility[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<IPVZUIStickerBookCommanderAbility> CommanderAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
