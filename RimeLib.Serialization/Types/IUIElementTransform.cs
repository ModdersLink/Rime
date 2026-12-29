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
	/// UIElementTransform, declared in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, ValueType in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
	/// </remarks>
	public interface IUIElementTransform
	{
		/// <remarks>
		/// Rotation: 'Vec3' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IVec3 Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationPivot: 'Vec3' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { x: 0.5, y: 0.5, z: 0.0 } in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IVec3 RotationPivot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Z: 'Float32' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float Z
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyName: 'CString' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: "" in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		string PropertyName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
