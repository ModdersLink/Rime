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
	/// BFUILeaderboardModelInterface, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUILeaderboardModelInterface :
		IStrictModelInterface
	{
		/// <remarks>
		/// Data: 'BFUILeaderboardModelInterfaceData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { LeaderboardId: "", numberOfPages: 0, HasData: false, IsLoading: false, LocalPlayerInList: false } in Glacier.<br/>
		/// </remarks>
		IBFUILeaderboardModelInterfaceData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
