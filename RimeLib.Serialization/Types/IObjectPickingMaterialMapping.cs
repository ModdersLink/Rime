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
	/// ObjectPickingMaterialMapping, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IObjectPickingMaterialMapping :
		IAsset
	{
		/// <remarks>
		/// Materials: 'ObjectPickingMaterial[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IObjectPickingMaterial> Materials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
