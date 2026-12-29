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
	/// PhysicsPartData, declared in Beyond, Casablanca, Contact, Excalibur, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IPhysicsPartData
	{
		/// <remarks>
		/// Aabb: 'AxisAlignedBox' in Beyond, Casablanca, Contact, Excalibur, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { min: { x: 0.0, y: 0.0, z: 0.0 }, max: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Casablanca, Contact, Excalibur, Genesis, Incom, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, { Min: { X: 0.0, Y: 0.0, Z: 0.0 }, Max: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		IAxisAlignedBox Aabb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformNode: 'GameObjectData' in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IGameObjectData? TransformNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
