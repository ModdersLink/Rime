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
	/// TextureBudgetCategory, declared in Dingo, Dingo_1.0.32.5, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, PVZGW3.<br/>
	/// </remarks>
	public interface ITextureBudgetCategory :
		IBudgetCategory
	{
		/// <remarks>
		/// TextureGroupNames: 'CString[]' in Dingo, Dingo_1.0.32.5, PVZGW3.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, PVZGW3.<br/>
		/// </remarks>
		IList<string> TextureGroupNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
