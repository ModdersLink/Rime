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
	/// MeshDefinitionShaderParameterEntityData, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IMeshDefinitionShaderParameterEntityData :
		IShaderParameterEntityData
	{
		/// <remarks>
		/// MeshSlot: 'MeshSlotCategory' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IMeshSlotCategory? MeshSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshTags: 'MeshDefinitionTag[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IMeshDefinitionTag?> MeshTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
