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
	/// DownloadedLegalDocArticleSource, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// Default of DynamicContentSource.SupportsArticleList: false in Whiteshark.<br/>
	/// </remarks>
	public interface IDownloadedLegalDocArticleSource :
		IDynamicContentSource
	{
		/// <remarks>
		/// DOCType: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "termsandconditions" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string DOCType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
