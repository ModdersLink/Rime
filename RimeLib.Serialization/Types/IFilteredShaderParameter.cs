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
	/// FilteredShaderParameter, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IFilteredShaderParameter
	{
		/// <remarks>
		/// VecParam: 'Vec4' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IVec4 VecParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureParam: 'TextureBaseAsset' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		ITextureBaseAsset? TextureParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// ParameterType: 'MaterialFilteredShaderParameterDataType' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		MaterialFilteredShaderParameterDataType ParameterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureHandle: 'Int32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		int TextureHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterHandle: 'UInt32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		uint ParameterHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputHash: 'Int32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		int InputHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolParam: 'Boolean' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		bool BoolParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BindingParameter: 'ShaderExpressionParameter' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IShaderExpressionParameter? BindingParameter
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

		/// <remarks>
		/// UsingES: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool UsingES
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionShaderParam: 'ShaderExpressionParameter' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IShaderExpressionParameter? ExpressionShaderParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionShaderParamDbKey: 'ParamDbKeySerialized' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in Madden26.<br/>
		/// </remarks>
		IParamDbKeySerialized ExpressionShaderParamDbKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
