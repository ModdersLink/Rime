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
	/// TurnInPlaceTune, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ITurnInPlaceTune :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// maxCruiseRotationSpeed: 'Float32' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: 1440.0 in Beyond, Contact.<br/>
		/// </remarks>
		float maxCruiseRotationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// whenMovingAngle: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 180.0 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		float whenMovingAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// slideSpinThreshold: 'Float32' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.25 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		float slideSpinThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// speed: 'Float32' in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Default: 360.0 in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		float speed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// whenStoppedAngle: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 180.0 in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		float whenStoppedAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// exitAngle: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 5.0 in Beyond.<br/>
		/// </remarks>
		float exitAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// accelAngle: 'Float32' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0.0 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		float accelAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// enableUTurn: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		bool enableUTurn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Speed: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 360.0 in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float Speed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x508c7bd5: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 180.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x508c7bd5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1e681ae8: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 180.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x1e681ae8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
