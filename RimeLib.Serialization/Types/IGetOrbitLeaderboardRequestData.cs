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
	/// GetOrbitLeaderboardRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IGetOrbitLeaderboardRequestData
	{
		/// <remarks>
		/// parameters: 'GetLeaderboardQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { name: "", offset: 0, count: 0, ownerIds: null, property: null, centered: false } in Contact.<br/>
		/// </remarks>
		IGetLeaderboardQueryParameters parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
