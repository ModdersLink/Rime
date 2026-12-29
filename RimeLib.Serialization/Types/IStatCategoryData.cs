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
	/// StatCategoryData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IStatCategoryData :
		ITreeNodeBase,
		I_type_0x6bb327b1,
		IDiceTreeNodeBase
	{
		/// <summary>
		/// The type of StatCategoryData.Categories, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IStatCategoryData?&gt;: 'StatCategoryData[]' from Casablanca, Kingston.<br/>
		/// IList&lt;I_type_0x6bb327b1?&gt;: '_type_0x6bb327b1[]' from Glacier.<br/>
		/// </remarks>
		public union CategoriesUnion(IList<IStatCategoryData?>, IList<I_type_0x6bb327b1?>);

		/// <remarks>
		/// Code: 'CString' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		string Code
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Categories: 'StatCategoryData[]' in Casablanca, Kingston, '_type_0x6bb327b1[]' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		CategoriesUnion Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Address: 'UInt32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		uint Address
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
