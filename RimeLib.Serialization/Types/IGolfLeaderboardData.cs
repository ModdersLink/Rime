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
	/// GolfLeaderboardData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfLeaderboardData :
		IDataContainer
	{
		/// <remarks>
		/// LeaderboardName: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string LeaderboardName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rows: 'GolfLeaderboardRow[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfLeaderboardRow?> Rows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
