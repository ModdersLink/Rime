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
	/// FootprintBiome, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IFootprintBiome :
		IFootprintNodeBase
	{
		/// <summary>
		/// The type of FootprintBiome.CategoriesForAllThemes, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IFootprintCategory?&gt;: 'FootprintCategory[]' from Glacier.<br/>
		/// IList&lt;IFootprintSize?&gt;: 'FootprintSize[]' from Kingston.<br/>
		/// </remarks>
		public union CategoriesForAllThemesUnion(IList<IFootprintCategory?>, IList<IFootprintSize?>);

		/// <remarks>
		/// Themes: 'FootprintBiomeTheme[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IFootprintBiomeTheme?> Themes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SizesForAllThemes: 'FootprintSize[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IFootprintSize?> SizesForAllThemes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoriesForAllThemes: 'FootprintCategory[]' in Glacier, 'FootprintSize[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		CategoriesForAllThemesUnion CategoriesForAllThemes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
