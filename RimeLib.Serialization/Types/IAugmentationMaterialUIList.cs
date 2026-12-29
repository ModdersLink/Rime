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
	/// AugmentationMaterialUIList, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IAugmentationMaterialUIList :
		IDataContainer
	{
		/// <remarks>
		/// AugmentationMaterials: 'AugmentationMaterialUIEntry[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IAugmentationMaterialUIEntry?> AugmentationMaterials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
