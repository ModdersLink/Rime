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
	/// VariationSpec, declared in DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI, Morrison.<br/>
	/// </remarks>
	public interface IVariationSpec
	{
		/// <remarks>
		/// VariationName: 'CString' in DAI, Morrison.<br/>
		/// Flags: LayoutImmutable in DAI, Morrison.<br/>
		/// Default: "" in DAI, Morrison.<br/>
		/// </remarks>
		string VariationName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderMapping: 'VariationShaderSwap[]' in DAI, Morrison.<br/>
		/// Flags: none in DAI, Morrison.<br/>
		/// </remarks>
		IList<IVariationShaderSwap> ShaderMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
