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
	/// TournamentSettings, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ITournamentSettings :
		ISystemSettings
	{
		/// <remarks>
		/// EndOfGameReport: 'TournamentStatsReport' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ITournamentStatsReport? EndOfGameReport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfRounds: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 3 in Casablanca.<br/>
		/// </remarks>
		int NumberOfRounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundsRequiredForWinning: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 2 in Casablanca.<br/>
		/// </remarks>
		int RoundsRequiredForWinning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
