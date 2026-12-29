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
	/// GameModeRankGating, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IGameModeRankGating
	{
		/// <summary>
		/// The type of GameModeRankGating.GameMode, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatCategoryData?: 'StatCategoryData' from Casablanca.<br/>
		/// IStatsCategoryBaseData?: 'StatsCategoryBaseData' from Tunguska.<br/>
		/// </remarks>
		public union GameModeUnion(IStatCategoryData?, IStatsCategoryBaseData?);

		/// <remarks>
		/// GameMode: 'StatCategoryData' in Casablanca, 'StatsCategoryBaseData' in Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		GameModeUnion GameMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankGateAsset: 'RankGateAsset' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IRankGateAsset? RankGateAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
