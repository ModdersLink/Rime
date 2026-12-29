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
	/// CraniumMaterialEditorEntityData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface ICraniumMaterialEditorEntityData :
		IEntityData
	{
		/// <remarks>
		/// DecalLibrary: 'CraniumMaterialDecalLibrary' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICraniumMaterialDecalLibrary? DecalLibrary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Textures: 'CraniumMaterialEditorTextureData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<ICraniumMaterialEditorTextureData> Textures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
