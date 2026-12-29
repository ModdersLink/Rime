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
	/// ArubaPresenceBackendData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IArubaPresenceBackendData :
		IPresenceBackendData
	{
		/// <remarks>
		/// UrlConfigList: 'UrlArubaConfig[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IUrlArubaConfig> UrlConfigList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequestRetryTimeouts: 'Float32[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<float> RequestRetryTimeouts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
