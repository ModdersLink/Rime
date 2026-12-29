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
	/// TelemetryHookParameterTransform, declared in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface ITelemetryHookParameterTransform
	{
		/// <remarks>
		/// Data: 'LinearTransform' in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		ILinearTransform Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterType: 'TelemetryParameterType' in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus.<br/>
		/// Default: 0 in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		TelemetryParameterType ParameterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterName: 'CString' in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus.<br/>
		/// Default: "" in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		string ParameterName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
