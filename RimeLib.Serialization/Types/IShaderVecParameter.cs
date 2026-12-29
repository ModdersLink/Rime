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
	/// ShaderVecParameter, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IShaderVecParameter
	{
		/// <remarks>
		/// ParamValue: 'Vec4' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec4 ParamValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VecParam: 'ShaderParameter' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IShaderParameter? VecParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
