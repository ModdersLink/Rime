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
	/// RuntimeTextureOverrideComponentData, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IRuntimeTextureOverrideComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// OverrideRuntimeTextureName: 'CString' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		string OverrideRuntimeTextureName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderParameterName: 'CString' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		string ShaderParameterName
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

		/// <remarks>
		/// DefaultToBlack: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool DefaultToBlack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateOnInit: 'Boolean' in Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Talladega, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		bool CreateOnInit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionShaderParameter: 'ExpressionParameterAsset' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IExpressionParameterAsset? ExpressionShaderParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
