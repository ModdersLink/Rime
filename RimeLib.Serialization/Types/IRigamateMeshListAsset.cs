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
	/// RigamateMeshListAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IRigamateMeshListAsset :
		IAsset
	{
		/// <summary>
		/// The type of RigamateMeshListAsset.Meshes, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IobjectBlueprint?&gt;: 'objectBlueprint[]' from Dingo.<br/>
		/// IList&lt;IObjectBlueprint?&gt;: 'ObjectBlueprint[]' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union MeshesUnion(IList<IobjectBlueprint?>, IList<IObjectBlueprint?>);

		/// <remarks>
		/// Meshes: 'objectBlueprint[]' in Dingo, 'ObjectBlueprint[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		MeshesUnion Meshes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
