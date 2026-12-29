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
	/// DelMarReplayFilterItemData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDelMarReplayFilterItemData :
		IDelMarItemData
	{
		/// <summary>
		/// The type of DelMarReplayFilterItemData.VisualEnvironment, which differs between games.
		/// </summary>
		/// <remarks>
		/// IobjectBlueprint?: 'objectBlueprint' from Dingo.<br/>
		/// IObjectBlueprint?: 'ObjectBlueprint' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union VisualEnvironmentUnion(IobjectBlueprint?, IObjectBlueprint?);

		/// <remarks>
		/// VisualEnvironment: 'objectBlueprint' in Dingo, 'ObjectBlueprint' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		VisualEnvironmentUnion VisualEnvironment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
