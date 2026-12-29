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
	/// RumbleEntityData, declared in Beyond, Contact, DAI, Genesis, Incom, Jupiter, Morrison, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Genesis, Incom, Jupiter, Morrison, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IRumbleEntityData :
		IEntityData
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in Beyond, Contact, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Morrison, Talladega.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Contact, Morrison, Talladega.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmplitudeCurve: 'FloatCurve' in Beyond, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Morrison, Talladega.<br/>
		/// </remarks>
		IFloatCurve? AmplitudeCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeadZone: 'Float32' in Beyond, Contact, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Talladega.<br/>
		/// Default: 0.0 in Beyond, Contact, Morrison, Talladega.<br/>
		/// </remarks>
		float DeadZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// High: 'Float32' in Beyond, Contact, DAI, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Incom, Morrison, Talladega, Walrus.<br/>
		/// Default: 0.0 in Beyond, Contact, DAI, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		float High
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attenuation: 'AttenuationType' in Beyond, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Talladega.<br/>
		/// Default: 0 in Beyond, Morrison, Talladega.<br/>
		/// </remarks>
		AttenuationType Attenuation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeDeltaType: 'TimeDeltaType' in Beyond, Contact, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Talladega.<br/>
		/// Default: 2 in Beyond, Contact, Morrison, Talladega.<br/>
		/// </remarks>
		TimeDeltaType TimeDeltaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Duration: 'Float32' in Beyond, Contact, DAI, Genesis, Incom, Jupiter, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Genesis, Incom, Jupiter, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Default: 0.0 in Beyond, Contact, DAI, Incom, Morrison, Talladega, Walrus, 0.5 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRange: 'Float32' in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Default: 0.0 in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// </remarks>
		float MinRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Low: 'Float32' in Beyond, Contact, DAI, Incom, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Incom, Morrison, Talladega, Walrus.<br/>
		/// Default: 0.0 in Beyond, Contact, DAI, Incom, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		float Low
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRange: 'Float32' in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Default: 0.0 in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// </remarks>
		float MaxRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Beyond, Contact, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Talladega.<br/>
		/// Default: false in Beyond, Contact, Morrison, Talladega.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Debug: 'Boolean' in Beyond, Contact, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison, Talladega.<br/>
		/// Default: false in Beyond, Contact, Morrison, Talladega.<br/>
		/// </remarks>
		bool Debug
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowFrequencyRumble: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float LowFrequencyRumble
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighFrequencyRumble: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float HighFrequencyRumble
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0 in Jupiter.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
