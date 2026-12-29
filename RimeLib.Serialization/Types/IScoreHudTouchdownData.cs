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
	/// ScoreHudTouchdownData, declared in Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25.<br/>
	/// </remarks>
	public interface IScoreHudTouchdownData :
		IScoreHudTakeoverData
	{
		/// <remarks>
		/// ScoreEvent: 'CString' in Madden25.<br/>
		/// Flags: LayoutImmutable in Madden25.<br/>
		/// Default: "" in Madden25.<br/>
		/// </remarks>
		string ScoreEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoringTeam: 'Int32' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		int ScoringTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
