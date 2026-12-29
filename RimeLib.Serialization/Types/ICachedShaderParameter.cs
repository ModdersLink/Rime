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
	/// CachedShaderParameter, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICachedShaderParameter :
		IDataContainer
	{
		/// <remarks>
		/// ParameterName: 'CString' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		string ParameterName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterHandle: 'ParamDbKeySerialized' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IParamDbKeySerialized ParameterHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ESParameter: 'ShaderExpressionParameter' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IShaderExpressionParameter? ESParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ESKey: 'ParamDbKeySerialized' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in FC26.<br/>
		/// </remarks>
		IParamDbKeySerialized ESKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
