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
	/// BoxInitializerData, declared in Beyond, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IBoxInitializerData :
		IFluidInitializerData
	{
		/// <remarks>
		/// HalfLengths: 'Vec3' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Madden25, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Madden25, Morrison.<br/>
		/// </remarks>
		IVec3 HalfLengths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
