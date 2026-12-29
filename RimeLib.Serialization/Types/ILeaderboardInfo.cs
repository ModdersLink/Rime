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
	/// LeaderboardInfo, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ILeaderboardInfo :
		IDataContainer
	{
		/// <remarks>
		/// EntryList: 'LeaderboardEntry[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ILeaderboardEntry?> EntryList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
