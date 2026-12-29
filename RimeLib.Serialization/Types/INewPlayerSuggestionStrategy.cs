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
	/// NewPlayerSuggestionStrategy, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface INewPlayerSuggestionStrategy :
		IGameModePickStrategy
	{
		/// <remarks>
		/// SuggestedGameMode: 'GameModeInformationAsset' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IGameModeInformationAsset? SuggestedGameMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundsPlayedOptionData: 'ProfileOptionData' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IProfileOptionData? RoundsPlayedOptionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppliesForHowManyRounds: 'Int32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 5 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		int AppliesForHowManyRounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
