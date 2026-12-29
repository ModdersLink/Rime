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
	/// AppearanceEditorPreset, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IAppearanceEditorPreset :
		IAsset
	{
		/// <summary>
		/// The type of AppearanceEditorPreset.PreviewBlueprint, which differs between games.
		/// </summary>
		/// <remarks>
		/// IobjectBlueprint?: 'objectBlueprint' from Dingo.<br/>
		/// IObjectBlueprint?: 'ObjectBlueprint' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union PreviewBlueprintUnion(IobjectBlueprint?, IObjectBlueprint?);

		/// <remarks>
		/// UsedItems: 'Asset[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IAsset?> UsedItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviewBlueprint: 'objectBlueprint' in Dingo, 'ObjectBlueprint' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		PreviewBlueprintUnion PreviewBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
