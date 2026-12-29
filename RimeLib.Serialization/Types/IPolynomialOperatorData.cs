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
	/// PolynomialOperatorData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPolynomialOperatorData :
		IEvaluatorData
	{
		/// <remarks>
		/// MaxClampResult: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxClampResult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinClampResult: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MinClampResult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstOperand: 'PolynomialTempData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, MaxClamp: 1.0, ScaleValue: 1.0, MinClamp: 0.0 } in Beyond, FC25, FC26, Madden25, Madden26, Talladega, { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, ScaleValue: 1.0, MinClamp: 0.0, MaxClamp: 1.0 } in Casablanca, Contact, DAI, Havana, Incom, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { Coefficients: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, ScaleValue: 1.0, MinClamp: 0.0, MaxClamp: 1.0 } in Dingo_1.0.32.5, { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, ScaleValueX: 1.0, MaxClamp: 1.0, ScaleValue: 1.0, MinClamp: 0.0 } in Excalibur, { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, ScaleValue: 1.0, MinClamp: 0.0, MaxClamp: 1.0, ScaleValueX: 1.0 } in Genesis, Jupiter, { Coefficients: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, MinClamp: 0.0, MaxClamp: 1.0, ScaleValue: 1.0 } in Glacier, { Coefficients: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, MaxClamp: 1.0, ScaleValue: 1.0, MinClamp: 0.0 } in Kingston, { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, ScaleValue: 1.0, MaxClamp: 1.0, MinClamp: 0.0 } in Morrison, { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, MinClamp: 0.0, ScaleValueX: 1.0, ScaleValue: 1.0, MaxClamp: 1.0 } in Roboto.<br/>
		/// </remarks>
		IPolynomialTempData FirstOperand
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondOperand: 'PolynomialTempData' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, MaxClamp: 1.0, ScaleValue: 1.0, MinClamp: 0.0 } in Beyond, FC25, FC26, Madden25, Madden26, Talladega, { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, ScaleValue: 1.0, MinClamp: 0.0, MaxClamp: 1.0 } in Casablanca, Contact, DAI, Havana, Incom, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { Coefficients: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, ScaleValue: 1.0, MinClamp: 0.0, MaxClamp: 1.0 } in Dingo_1.0.32.5, { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, ScaleValueX: 1.0, MaxClamp: 1.0, ScaleValue: 1.0, MinClamp: 0.0 } in Excalibur, { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, ScaleValue: 1.0, MinClamp: 0.0, MaxClamp: 1.0, ScaleValueX: 1.0 } in Genesis, Jupiter, { Coefficients: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, MinClamp: 0.0, MaxClamp: 1.0, ScaleValue: 1.0 } in Glacier, { Coefficients: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, MaxClamp: 1.0, ScaleValue: 1.0, MinClamp: 0.0 } in Kingston, { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, ScaleValue: 1.0, MaxClamp: 1.0, MinClamp: 0.0 } in Morrison, { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, MinClamp: 0.0, ScaleValueX: 1.0, ScaleValue: 1.0, MaxClamp: 1.0 } in Roboto.<br/>
		/// </remarks>
		IPolynomialTempData SecondOperand
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Operation: 'PolynomialOperation' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		PolynomialOperation Operation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xff25ce39: 'PolynomialTempData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, ScaleValue: 1.0, MinClamp: 0.0, MaxClamp: 1.0 } in Dingo.<br/>
		/// </remarks>
		IPolynomialTempData _field_0xff25ce39
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbd373abb: 'PolynomialTempData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Coefficients: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, ScaleValue: 1.0, MinClamp: 0.0, MaxClamp: 1.0 } in Dingo.<br/>
		/// </remarks>
		IPolynomialTempData _field_0xbd373abb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
