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
	/// BFUIPlatoonPendingApplicationModelInterface, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIPlatoonPendingApplicationModelInterface :
		IStrictModelInterface
	{
		/// <remarks>
		/// ApplicationResponse: 'BFUIPlatoonPendingApplicationResponse' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { PlatoonSummary: { CreationDateRaw: 0, Id: "", Tag: null, creationDate: null, Name: null, Description: null, AccessType: 0, MemberCount: 0 }, Application: { ApplicationDate: null, ApplicationDateRaw: 0, Id: "", Name: null }, LoadingState: 0, HasApplication: false } in Glacier.<br/>
		/// </remarks>
		IBFUIPlatoonPendingApplicationResponse ApplicationResponse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
