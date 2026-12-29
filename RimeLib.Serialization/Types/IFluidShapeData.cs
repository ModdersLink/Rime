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
	/// FluidShapeData, declared in Beyond, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IFluidShapeData :
		IDataContainer
	{
		/// <remarks>
		/// IsEnabled: 'Boolean' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: true in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		bool IsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntityTransform: 'Mat4' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: { m11: 1.0, m12: 0.0, m13: 0.0, m14: 0.0, m21: 0.0, m22: 1.0, m23: 0.0, m24: 0.0, m31: 0.0, m32: 0.0, m33: 1.0, m34: 0.0, m41: 0.0, m42: 0.0, m43: 0.0, m44: 1.0 } in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		IMat4 EntityTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
