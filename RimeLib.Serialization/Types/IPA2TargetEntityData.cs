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
	/// PA2TargetEntityData, declared in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IPA2TargetEntityData :
		IEntityData
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, FC25, Incom, Morrison, Talladega, Walrus, Blittable in FC26, Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Contact, FC25, FC26, Incom, Morrison, Talladega, Walrus, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetType: 'PA2TargetType' in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Incom, Morrison, Talladega, Walrus, Blittable in FC26, Glacier.<br/>
		/// Default: 0 in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		PA2TargetType TargetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingMode: 'PA2TargetingMode' in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Incom, Morrison, Talladega, Walrus, Blittable in FC26, Glacier.<br/>
		/// Default: 0 in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		PA2TargetingMode TargetingMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Incom, Morrison, Talladega, Walrus, Blittable in FC26, Glacier.<br/>
		/// Default: 25.0 in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Incom, Morrison, Talladega, Walrus, Blittable in FC26, Glacier.<br/>
		/// Default: true in Beyond, Contact, FC25, FC26, Glacier, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
