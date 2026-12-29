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
	/// CasablancaShowRoyaleEndOfRoundMessage, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ICasablancaShowRoyaleEndOfRoundMessage :
		IEndOfRoundPayload
	{
		/// <remarks>
		/// LocalTeamScoreboard: 'UIScoreboardTeamColumn' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUIScoreboardTeamColumn? LocalTeamScoreboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinalStanding: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		int FinalStanding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTeams: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		int MaxTeams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
