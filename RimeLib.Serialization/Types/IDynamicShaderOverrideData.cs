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
	/// DynamicShaderOverrideData, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IDynamicShaderOverrideData :
		IDataContainer
	{
		/// <remarks>
		/// MeshSlot: 'MeshSlotCategory' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IMeshSlotCategory? MeshSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Vec4' in Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec4 Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterName: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "" in Kingston.<br/>
		/// </remarks>
		string ParameterName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
