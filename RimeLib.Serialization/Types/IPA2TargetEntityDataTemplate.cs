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
	/// PA2TargetEntityDataTemplate, declared in Beyond, FC25, FC26, Glacier, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IPA2TargetEntityDataTemplate :
		ITemplate
	{
		/// <remarks>
		/// TargetType: 'PA2TargetType' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		PA2TargetType TargetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: 25.0 in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, FC25, FC26, Morrison, Talladega, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingMode: 'PA2TargetingMode' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		PA2TargetingMode TargetingMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: true in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		new bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasTargetingMode: 'Boolean' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		bool HasTargetingMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasTargetType: 'Boolean' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		bool HasTargetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasTransform: 'Boolean' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		bool HasTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasRadius: 'Boolean' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		bool HasRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasEnabled: 'Boolean' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		bool HasEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
