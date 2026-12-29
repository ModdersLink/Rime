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
	/// LuaItemBuilderEntityData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
	/// </remarks>
	public interface ILuaItemBuilderEntityData :
		IEntityData
	{
		/// <remarks>
		/// LuaFunction: 'CString' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, LayoutImmutable in FC25.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		string LuaFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LuaAsset: 'LuaAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		ILuaAsset? LuaAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitData: 'DataContainer' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// </remarks>
		IDataContainer? InitData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutDataType: 'TypeRef' in Dingo, Dingo_1.0.32.5, FC25, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, LayoutImmutable in FC25.<br/>
		/// </remarks>
		TypeRef OutDataType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderParams: 'LuaShaderParamBindingAsset' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		ILuaShaderParamBindingAsset? ShaderParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
