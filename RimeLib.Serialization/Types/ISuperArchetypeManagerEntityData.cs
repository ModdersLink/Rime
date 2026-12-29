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
	/// SuperArchetypeManagerEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface ISuperArchetypeManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// ArcheTypeTagMapping: 'ArchetypeToTagMapping[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IArchetypeToTagMapping> ArcheTypeTagMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredItemTags: 'ItemTagId[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IItemTagId?> RequiredItemTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
