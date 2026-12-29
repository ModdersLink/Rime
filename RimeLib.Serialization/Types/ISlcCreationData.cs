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
	/// SlcCreationData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISlcCreationData :
		IAsset
	{
		/// <summary>
		/// The type of SlcCreationData.UniformVisuals, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from Madden25.<br/>
		/// IUniformVisuals?: 'UniformVisuals' from Madden26.<br/>
		/// </remarks>
		public union UniformVisualsUnion(Void, IUniformVisuals?);

		/// <remarks>
		/// BowlVisuals: 'BowlVisuals' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IBowlVisuals? BowlVisuals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniformVisuals: 'Void' in Madden25, 'UniformVisuals' in Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		UniformVisualsUnion UniformVisuals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamFaction: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string TeamFaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchVisuals: 'MatchVisuals' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IMatchVisuals? MatchVisuals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConferenceVisuals: 'ConferenceVisuals' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IConferenceVisuals? ConferenceVisuals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RivalryVisuals: 'RivalryVisuals' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IRivalryVisuals? RivalryVisuals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamVisuals: 'TeamVisuals' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ITeamVisuals? TeamVisuals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrowdVisuals: 'CrowdVisuals' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ICrowdVisuals? CrowdVisuals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpponentConferenceVisuals: 'ConferenceVisuals' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IConferenceVisuals? OpponentConferenceVisuals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
