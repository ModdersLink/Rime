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
	/// DownloadedLegalDocArticle, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IDownloadedLegalDocArticle :
		IDynamicContentArticle
	{
		/// <summary>
		/// The type of DownloadedLegalDocArticle.Data, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedString?: 'LocalizedString' from Incom, Walrus.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union DataUnion(ILocalizedString?, string);

		/// <remarks>
		/// Data: 'LocalizedString' in Incom, Walrus, 'CString' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		DataUnion Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
