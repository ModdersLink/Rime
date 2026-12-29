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
	/// Vec4QuantizationScaleOverride, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IVec4QuantizationScaleOverride :
		IDataContainer
	{
		/// <remarks>
		/// Scale: 'Vec4' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 100.0, Y: 100.0, Z: 100.0, w: 100.0 } in Glacier.<br/>
		/// </remarks>
		IVec4 Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Vec4' in Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 100.0, Y: 100.0, Z: 100.0, w: 100.0 } in Kingston.<br/>
		/// </remarks>
		IVec4 Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
