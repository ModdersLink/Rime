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
	/// SyncedVec3EntityData, declared in Beyond, Casablanca, Contact, DAI, Incom, Morrison, Pamplona, Talladega, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Incom, Morrison, Pamplona, Talladega, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ISyncedVec3EntityData :
		IEntityData
	{
		/// <remarks>
		/// In: 'Vec3' in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Contact, DAI, Morrison, Talladega.<br/>
		/// </remarks>
		IVec3 In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Interpolate: 'Boolean' in Beyond, Casablanca, Contact, DAI, Incom, Morrison, Pamplona, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Incom, Morrison, Pamplona, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Incom, Morrison, Pamplona, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Interpolate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Precision: 'SyncedFloatPrecision' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Whiteshark.<br/>
		/// Default: 32 in Casablanca, Tunguska, Whiteshark.<br/>
		/// </remarks>
		SyncedFloatPrecision Precision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Float32' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Tunguska, Whiteshark.<br/>
		/// </remarks>
		float Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
