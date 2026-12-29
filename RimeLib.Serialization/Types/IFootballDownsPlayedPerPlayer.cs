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
	/// FootballDownsPlayedPerPlayer, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballDownsPlayedPerPlayer :
		IAsset
	{
		/// <remarks>
		/// HomePlayerDowns: 'FootballPlayerDowns[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IFootballPlayerDowns> HomePlayerDowns
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwayPlayerDowns: 'FootballPlayerDowns[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IFootballPlayerDowns> AwayPlayerDowns
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
