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
	/// LanguageCollectionElement, declared in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ILanguageCollectionElement :
		IDataContainer
	{
		/// <remarks>
		/// Language: 'CString' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		string Language
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LanguageStringId: 'LocalizedStringId' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ILocalizedStringId? LanguageStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
