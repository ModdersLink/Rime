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
	/// OpticksHighlightsDataList, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IOpticksHighlightsDataList :
		IDataContainer
	{
		/// <summary>
		/// The type of OpticksHighlightsDataList.Array, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IOpticksGameHighlightsData?&gt;: 'OpticksGameHighlightsData[]' from FC25.<br/>
		/// IList&lt;IOpticksHighlightsData?&gt;: 'OpticksHighlightsData[]' from FC26.<br/>
		/// </remarks>
		public union ArrayUnion(IList<IOpticksGameHighlightsData?>, IList<IOpticksHighlightsData?>);

		/// <remarks>
		/// Array: 'OpticksGameHighlightsData[]' in FC25, 'OpticksHighlightsData[]' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ArrayUnion Array
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
