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
	/// HierarchySelectionInfoComponentData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IHierarchySelectionInfoComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Info: 'HierarchySelectionInfo' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IHierarchySelectionInfo? Info
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectionTags: 'EntityTag[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IEntityTag> SelectionTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
