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
	/// BeatElement, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IBeatElement :
		IGameDataContainer
	{
		/// <remarks>
		/// BeatTemplateInternal: 'BeatElement' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IBeatElement? BeatTemplateInternal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseName: 'CString' in Beyond, Glacier, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison, none in Glacier.<br/>
		/// Default: "" in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		string BaseName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeatInstanceId: 'BeatInstanceId' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable in Beyond, Glacier, Morrison.<br/>
		/// Default: { Id: 0 } in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IBeatInstanceId BeatInstanceId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeatTemplateId: 'BeatTemplateId' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable in Beyond, Glacier, Morrison.<br/>
		/// Default: { Id: 0 } in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IBeatTemplateId BeatTemplateId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeatName: 'CString' in Beyond, Glacier, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison, none in Glacier.<br/>
		/// Default: "" in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		string BeatName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scope: 'BeatScope' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 1 in Beyond, 0 in Glacier, Morrison.<br/>
		/// </remarks>
		BeatScope Scope
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBasedOnTemplate: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool IsBasedOnTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
