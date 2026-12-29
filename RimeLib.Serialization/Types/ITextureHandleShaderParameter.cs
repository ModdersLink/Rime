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
	/// TextureHandleShaderParameter, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface ITextureHandleShaderParameter
	{
		/// <remarks>
		/// ParameterName: 'CString' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		string ParameterName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Int32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		int Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureHandle: 'GeneratedTextureHandle' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IGeneratedTextureHandle TextureHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterKey: 'ParamDbKeyData' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Data: null } in Madden26.<br/>
		/// </remarks>
		IParamDbKeyData ParameterKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
