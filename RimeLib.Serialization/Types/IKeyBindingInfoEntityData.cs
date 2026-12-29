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
	/// KeyBindingInfoEntityData, declared in Beyond, Incom, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison.<br/>
	/// </remarks>
	public interface IKeyBindingInfoEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of KeyBindingInfoEntityData.ConceptIdentifier, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Beyond, Morrison.<br/>
		/// int: 'Int32' from Incom.<br/>
		/// </remarks>
		public union ConceptIdentifierUnion(InputConceptIdentifier, int);

		/// <remarks>
		/// InputMap: 'CString' in Beyond, Incom, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: "" in Beyond, Incom, Morrison.<br/>
		/// </remarks>
		string InputMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkupImageStyle: 'Rime_TextureMarkupImageStyle' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		Rime_TextureMarkupImageStyle MarkupImageStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConceptIdentifier: 'InputConceptIdentifier' in Beyond, Morrison, 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: -1384368388 in Beyond, Morrison, 0 in Incom.<br/>
		/// </remarks>
		ConceptIdentifierUnion ConceptIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Negate: 'Boolean' in Beyond, Incom, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison.<br/>
		/// Default: false in Beyond, Incom, Morrison.<br/>
		/// </remarks>
		bool Negate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Signed: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool Signed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
