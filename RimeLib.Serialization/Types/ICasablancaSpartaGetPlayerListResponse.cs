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
	/// CasablancaSpartaGetPlayerListResponse, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ICasablancaSpartaGetPlayerListResponse :
		ISpartaPayload
	{
		/// <remarks>
		/// PlayerList: 'SpartaPlayerList' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Players: null, Teams: null } in Casablanca.<br/>
		/// </remarks>
		ISpartaPlayerList PlayerList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
