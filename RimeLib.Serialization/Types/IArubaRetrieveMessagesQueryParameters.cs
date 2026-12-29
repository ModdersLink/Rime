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
	/// ArubaRetrieveMessagesQueryParameters, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IArubaRetrieveMessagesQueryParameters
	{
		/// <remarks>
		/// requestId: 'Int64' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		long requestId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// messagesRequest: 'MessagesV3Request' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { govId: "", clientId: "", yob: "", age: 0, geo: "", debugIp: "", rand: 0, pidMap: null, didMap: null, State: null, isDebug: false } in Contact.<br/>
		/// </remarks>
		IMessagesV3Request messagesRequest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// destinations: 'CString[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<string> destinations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
