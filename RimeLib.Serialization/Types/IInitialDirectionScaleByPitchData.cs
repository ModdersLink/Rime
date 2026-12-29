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
	/// InitialDirectionScaleByPitchData, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, Blittable | ValueType in Contact, DAI, Glacier, Havana, Kingston, PVZGW1, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IInitialDirectionScaleByPitchData
	{
		/// <remarks>
		/// InitialDirectionScale: 'Vec3' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Casablanca, Contact, DAI, Havana, Incom, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 InitialDirectionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
