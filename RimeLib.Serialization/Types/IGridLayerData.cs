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
	/// GridLayerData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IGridLayerData :
		ILayerData
	{
		/// <remarks>
		/// CellSize: 'Vec3' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 64.0, y: 0.0, z: 64.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IVec3 CellSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
