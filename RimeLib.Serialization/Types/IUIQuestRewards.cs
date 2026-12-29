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
	/// UIQuestRewards, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIQuestRewards :
		IDataContainer
	{
		/// <remarks>
		/// ItemRewards: 'UIGameConfigQuestRewardTicketInfo[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIGameConfigQuestRewardTicketInfo?> ItemRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrencyRewards: 'UIGameConfigQuestRewardBalance[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIGameConfigQuestRewardBalance?> CurrencyRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
