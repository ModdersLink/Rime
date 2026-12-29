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
	/// BeatFlowReferenceData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IBeatFlowReferenceData :
		IBeatData
	{
		/// <remarks>
		/// BeatFlowInstanceId: 'BeatInstanceId' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable in Beyond, Glacier, Morrison.<br/>
		/// Default: { Id: 0 } in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IBeatInstanceId BeatFlowInstanceId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeatFlowTemplateId: 'BeatTemplateId' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable in Beyond, Glacier, Morrison.<br/>
		/// Default: { Id: 0 } in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IBeatTemplateId BeatFlowTemplateId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
