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
	/// ShaderBuffEffectData, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IShaderBuffEffectData :
		IBuffEffectData
	{
		/// <remarks>
		/// Parameter: 'CString' in PVZGW1, PVZGW2.<br/>
		/// Flags: LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: "" in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		string Parameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Vec4' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IVec4 Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
