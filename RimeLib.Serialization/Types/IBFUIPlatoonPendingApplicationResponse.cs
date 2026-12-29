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
	/// BFUIPlatoonPendingApplicationResponse, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUIPlatoonPendingApplicationResponse
	{
		/// <remarks>
		/// PlatoonSummary: 'BFUIPlatoonSummary' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { CreationDateRaw: 0, Id: "", Tag: null, creationDate: null, Name: null, Description: null, AccessType: 0, MemberCount: 0 } in Glacier.<br/>
		/// </remarks>
		IBFUIPlatoonSummary PlatoonSummary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Application: 'BFUIPlatoonPendingApplication' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ApplicationDate: null, ApplicationDateRaw: 0, Id: "", Name: null } in Glacier.<br/>
		/// </remarks>
		IBFUIPlatoonPendingApplication Application
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingState: 'BFUIPlatoonLoadingState' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		BFUIPlatoonLoadingState LoadingState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasApplication: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool HasApplication
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
