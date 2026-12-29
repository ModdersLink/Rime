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
	/// LinearMovingBodyData, declared in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ILinearMovingBodyData :
		IMovingBodyData
	{
		/// <remarks>
		/// Axis: 'Vec3' in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { X: 0.0, Y: 0.0, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 Axis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// End: 'EndPointData' in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, Genesis, Havana, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { SpringDamping: 0.0, SpringAcceleration: 1.0, Pos: 0.0, EndDamping: 0.2, SpringLength: 0.0 } in Beyond, Excalibur, Kingston, Talladega, { Pos: 0.0, EndDamping: 0.2, SpringLength: 0.0, SpringAcceleration: 1.0, SpringDamping: 0.0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { SpringAcceleration: 1.0, EndDamping: 0.2, SpringDamping: 0.0, SpringLength: 0.0, Pos: 0.0 } in Morrison, { SpringLength: 0.0, SpringDamping: 0.0, EndDamping: 0.2, SpringAcceleration: 1.0, Pos: 0.0 } in Roboto.<br/>
		/// </remarks>
		IEndPointData End
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Start: 'EndPointData' in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, Genesis, Havana, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { SpringDamping: 0.0, SpringAcceleration: 1.0, Pos: 0.0, EndDamping: 0.2, SpringLength: 0.0 } in Beyond, Excalibur, Kingston, Talladega, { Pos: 0.0, EndDamping: 0.2, SpringLength: 0.0, SpringAcceleration: 1.0, SpringDamping: 0.0 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { SpringAcceleration: 1.0, EndDamping: 0.2, SpringDamping: 0.0, SpringLength: 0.0, Pos: 0.0 } in Morrison, { SpringLength: 0.0, SpringDamping: 0.0, EndDamping: 0.2, SpringAcceleration: 1.0, Pos: 0.0 } in Roboto.<br/>
		/// </remarks>
		IEndPointData Start
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
