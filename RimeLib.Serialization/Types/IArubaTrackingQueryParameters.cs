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
	/// ArubaTrackingQueryParameters, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IArubaTrackingQueryParameters
	{
		/// <remarks>
		/// trackingRequest: 'TrackingV3Request' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { govId: "", clientId: "", tId: "", tIdT: "", pidMap: null, trackingTagList: null } in Contact.<br/>
		/// </remarks>
		ITrackingV3Request trackingRequest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// trackingType: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string trackingType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
