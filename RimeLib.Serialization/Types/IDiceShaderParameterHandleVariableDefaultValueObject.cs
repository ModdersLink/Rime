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
	/// DiceShaderParameterHandleVariableDefaultValueObject, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceShaderParameterHandleVariableDefaultValueObject :
		IDiceVariableDefaultValueObject
	{
		/// <remarks>
		/// ParameterName: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string ParameterName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameter: 'ShaderExpressionParameter' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IShaderExpressionParameter? Parameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterKey: 'ParamDbKeySerialized' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in Glacier.<br/>
		/// </remarks>
		IParamDbKeySerialized ParameterKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
