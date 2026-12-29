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
	/// LuaShaderParamBindingAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
	/// </remarks>
	public interface ILuaShaderParamBindingAsset :
		IAsset
	{
		/// <remarks>
		/// RuntimeEntries: 'LuaShaderParamBindingRuntimeEntry[]' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		IList<ILuaShaderParamBindingRuntimeEntry> RuntimeEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
