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
	/// CasablancaSpartaBattlepackRevealMessage, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ICasablancaSpartaBattlepackRevealMessage :
		ISpartaPayload
	{
		/// <remarks>
		/// Items: 'BattlepackItem[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBattlepackItem?> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RevealItem: 'BattlepackItem' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IBattlepackItem? RevealItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
