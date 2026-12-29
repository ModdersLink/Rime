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
	/// MeshSlotUnlocksFilter, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IMeshSlotUnlocksFilter :
		IMeshDefinitionUnlocksFilter
	{
		/// <remarks>
		/// FilterMeshSlotCategoryIds: 'UInt32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<uint> FilterMeshSlotCategoryIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
