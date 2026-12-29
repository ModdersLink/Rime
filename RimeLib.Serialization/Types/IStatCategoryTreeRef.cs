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
	/// StatCategoryTreeRef, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IStatCategoryTreeRef :
		I_type_0x6bb327b1
	{
		/// <remarks>
		/// CategoryTrees: 'StatCategorySubtree[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IStatCategorySubtree?> CategoryTrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
