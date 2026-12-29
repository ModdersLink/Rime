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
	/// StrikeTeamPurchaseResultDto, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IStrikeTeamPurchaseResultDto :
		IDataContainer
	{
		/// <remarks>
		/// currencyBalance: 'UserCurrencyDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { name: "", balance: 0 } in Contact.<br/>
		/// </remarks>
		IUserCurrencyDto currencyBalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// team: 'StrikeTeamDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IStrikeTeamDto? team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
