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
	/// BFUIPlatoonSearchResultModelInterface, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIPlatoonSearchResultModelInterface :
		IStrictModelInterface
	{
		/// <remarks>
		/// SearchResult: 'BFUIPlatoonSearchResult' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SearchRequest: { searchTerm: "", PageSize: 0, PageNumber: 0, ExcludeFullPlatoons: false }, SearchResults: null, LoadingState: 0 } in Glacier.<br/>
		/// </remarks>
		IBFUIPlatoonSearchResult SearchResult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
