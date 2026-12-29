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
	/// ArubaRetrieveMessagesRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IArubaRetrieveMessagesRequestData
	{
		/// <remarks>
		/// parameters: 'ArubaRetrieveMessagesQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { requestId: 0, messagesRequest: { govId: "", clientId: "", yob: "", age: 0, geo: "", debugIp: "", rand: 0, pidMap: null, didMap: null, State: null, isDebug: false }, destinations: null } in Contact.<br/>
		/// </remarks>
		IArubaRetrieveMessagesQueryParameters parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
