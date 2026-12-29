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
	/// RuntimeTextureOverrideStaticState, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IRuntimeTextureOverrideStaticState
	{
		/// <remarks>
		/// TextureNameHash: 'UInt32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		uint TextureNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamNameHash: 'ParamDbKeyData' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Default: { Data: null } in FC25, FC26, Madden25, Madden26, { Data: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } } in Talladega.<br/>
		/// </remarks>
		IParamDbKeyData ParamNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterBlock: 'ParamDbBlockHandle' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IParamDbBlockHandle ParameterBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamKeyES: 'ParamDbKeyData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Data: null } in FC26.<br/>
		/// </remarks>
		IParamDbKeyData ParamKeyES
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamBlockHandle: 'ShaderParameterBlockHandle' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IShaderParameterBlockHandle ParamBlockHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
