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
	/// PlayerList, declared in FC25, FC26, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Walrus.<br/>
	/// </remarks>
	public interface IPlayerList :
		IDataContainer
	{
		/// <remarks>
		/// PlayerData: 'PlayerDbData[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IPlayerDbData> PlayerData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Players: 'PlayerScoreInfo[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IPlayerScoreInfo?> Players
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
