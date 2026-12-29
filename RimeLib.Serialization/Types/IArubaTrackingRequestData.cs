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
	/// ArubaTrackingRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IArubaTrackingRequestData
	{
		/// <remarks>
		/// parameters: 'ArubaTrackingQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { trackingRequest: { govId: "", clientId: "", tId: "", tIdT: "", pidMap: null, trackingTagList: null }, trackingType: "" } in Contact.<br/>
		/// </remarks>
		IArubaTrackingQueryParameters parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
