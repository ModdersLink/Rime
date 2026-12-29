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
	/// LocalFrontendArticleSource, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// Default of DynamicContentSource.SupportsArticleList: false in Whiteshark.<br/>
	/// </remarks>
	public interface ILocalFrontendArticleSource :
		IDynamicContentSource
	{
		/// <summary>
		/// The type of LocalFrontendArticleSource.Article, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDynamicContentSourceBackupArticle?: 'DynamicContentSourceBackupArticle' from Incom, Walrus.<br/>
		/// IFrontendPlateArticle?: 'FrontendPlateArticle' from Whiteshark.<br/>
		/// </remarks>
		public union ArticleUnion(IDynamicContentSourceBackupArticle?, IFrontendPlateArticle?);

		/// <remarks>
		/// Article: 'DynamicContentSourceBackupArticle' in Incom, Walrus, 'FrontendPlateArticle' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		ArticleUnion Article
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
