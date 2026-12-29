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
	/// StrikeTeamsDtoList, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IStrikeTeamsDtoList :
		IDataContainer
	{
		/// <remarks>
		/// nextPurchaseCosts: 'JsonMap' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IJsonMap? nextPurchaseCosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// teams: 'CappedStrikeTeamDtoList' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { totalCount: 0, list: null, cap: 0 } in Contact.<br/>
		/// </remarks>
		ICappedStrikeTeamDtoList teams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
