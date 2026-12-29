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
	/// VehicleLinearMovingBodyData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IVehicleLinearMovingBodyData :
		IVehicleMovingBodyData
	{
		/// <remarks>
		/// Axis: 'Vec3' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec3 Axis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// End: 'VehicleEndPointData' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Default: { SpringDamping: 0.0, SpringAcceleration: 1.0, Pos: 0.0, EndDamping: 0.2, SpringLength: 0.0 } in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, { EndDamping: 0.2, _field_0x34d28497: 0.0, Pos: 0.0, SpringAcceleration: 1.0, _field_0x9c6b17bb: 0.0 } in Dingo, { SpringAcceleration: 1.0, SpringLength: 0.0, Pos: 0.0, EndDamping: 0.2, SpringDamping: 0.0 } in Dingo_1.0.32.5, { SpringAcceleration: 1.0, EndDamping: 0.2, SpringDamping: 0.0, SpringLength: 0.0, Pos: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVehicleEndPointData End
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Start: 'VehicleEndPointData' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Default: { SpringDamping: 0.0, SpringAcceleration: 1.0, Pos: 0.0, EndDamping: 0.2, SpringLength: 0.0 } in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, { EndDamping: 0.2, _field_0x34d28497: 0.0, Pos: 0.0, SpringAcceleration: 1.0, _field_0x9c6b17bb: 0.0 } in Dingo, { SpringAcceleration: 1.0, SpringLength: 0.0, Pos: 0.0, EndDamping: 0.2, SpringDamping: 0.0 } in Dingo_1.0.32.5, { SpringAcceleration: 1.0, EndDamping: 0.2, SpringDamping: 0.0, SpringLength: 0.0, Pos: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVehicleEndPointData Start
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
