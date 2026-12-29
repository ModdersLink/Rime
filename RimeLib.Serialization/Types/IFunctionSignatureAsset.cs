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
	/// FunctionSignatureAsset, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IFunctionSignatureAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ParameterTypes: 'ParameterTypeEntry[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IParameterTypeEntry> ParameterTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeReturnType: 'TypeRef' in Roboto.<br/>
		/// Flags: LayoutImmutable in Roboto.<br/>
		/// </remarks>
		TypeRef RuntimeReturnType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
