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
	/// GetUserMissionsRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IGetUserMissionsRequestData
	{
		/// <remarks>
		/// parameters: 'GetUserMissionsQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { afterMissionId: "", playthroughId: "", count: 0, offset: 0, includeDefinitions: false, includeExpired: false } in Contact.<br/>
		/// </remarks>
		IGetUserMissionsQueryParameters parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
