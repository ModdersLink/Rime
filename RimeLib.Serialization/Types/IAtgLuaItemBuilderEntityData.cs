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
	/// AtgLuaItemBuilderEntityData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IAtgLuaItemBuilderEntityData :
		IEntityData
	{
		/// <remarks>
		/// Globals: 'AtgLuaGlobalItem[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IAtgLuaGlobalItem> Globals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderParams: 'LuaShaderParamBindingAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ILuaShaderParamBindingAsset? ShaderParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LuaAsset: 'LuaAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ILuaAsset? LuaAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LuaFunction: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string LuaFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutDataType: 'TypeRef' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		TypeRef OutDataType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitDataCount: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int InitDataCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
