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
	/// HierarchySelectionGeneratorEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IHierarchySelectionGeneratorEntityData :
		IEntityData
	{
		/// <remarks>
		/// ExtraSelectionInfo: 'RelatedHierarchySelectionInfo' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { SelectionInfo: null, GlobalTags: { Tags: null } } in Morrison.<br/>
		/// </remarks>
		IRelatedHierarchySelectionInfo ExtraSelectionInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'SelectionGeneratorParams' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ISelectionGeneratorParams? Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppendExtraSelectionInfo: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool AppendExtraSelectionInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
