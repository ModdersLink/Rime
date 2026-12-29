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
	/// FrontendPlateArticleList, declared in Incom, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Whiteshark.<br/>
	/// </remarks>
	public interface IFrontendPlateArticleList :
		IDynamicContentArticleList
	{
		/// <remarks>
		/// Articles: 'FrontendPlateArticle[]' in Incom, Whiteshark.<br/>
		/// Flags: none in Incom, Whiteshark.<br/>
		/// </remarks>
		new IList<IFrontendPlateArticle?> Articles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
