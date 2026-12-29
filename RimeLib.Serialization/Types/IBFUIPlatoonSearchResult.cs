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
	/// BFUIPlatoonSearchResult, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUIPlatoonSearchResult
	{
		/// <remarks>
		/// SearchRequest: 'BFUIPlatoonSearchRequest' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { searchTerm: "", PageSize: 0, PageNumber: 0, ExcludeFullPlatoons: false } in Glacier.<br/>
		/// </remarks>
		IBFUIPlatoonSearchRequest SearchRequest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SearchResults: '_type_0x41dc471c[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x41dc471c> SearchResults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingState: 'BFUIPlatoonLoadingState' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		BFUIPlatoonLoadingState LoadingState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
