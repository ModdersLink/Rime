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
	/// LeaderboardDto, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ILeaderboardDto :
		IDataContainer
	{
		/// <remarks>
		/// identifier: 'LeaderboardIdentifierDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { name: "", propertyValueMap: null } in Contact.<br/>
		/// </remarks>
		ILeaderboardIdentifierDto identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// rows: 'LeaderboardRowDto[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ILeaderboardRowDto> rows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
