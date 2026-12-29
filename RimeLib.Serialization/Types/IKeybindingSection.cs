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
	/// KeybindingSection, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IKeybindingSection
	{
		/// <remarks>
		/// ConceptIdentifiers: 'InputConceptIdentifier[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<InputConceptIdentifier> ConceptIdentifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputMapId: 'CString' in Beyond, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: "" in Beyond, Morrison.<br/>
		/// </remarks>
		string InputMapId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeaderName: 'BWLocalizedStringReference' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { StringId: 0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference HeaderName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasHeader: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasHeader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
