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
	/// PracticeRangeScoreboardRowHighScoreConfig, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IPracticeRangeScoreboardRowHighScoreConfig :
		IPracticeRangeScoreboardRowBaseConfig
	{
		/// <remarks>
		/// HighScore: 'ScoreboardRowProfileOptions' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { OnePlayerScoreProfileOption: null, MultiPlayerScoreProfileOption: null } in Casablanca.<br/>
		/// </remarks>
		IScoreboardRowProfileOptions HighScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
