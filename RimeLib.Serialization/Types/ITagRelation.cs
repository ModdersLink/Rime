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
	/// TagRelation, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface ITagRelation :
		IDataContainer
	{
		/// <remarks>
		/// ItemTag: 'ItemTag' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IItemTag? ItemTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelatedTags: 'ItemTag[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IItemTag?> RelatedTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
