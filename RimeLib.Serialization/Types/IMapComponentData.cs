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
	/// MapComponentData, declared in Casablanca, Pamplona, Tunguska, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IMapComponentData :
		IVisualEnvironmentComponentData
	{
		/// <remarks>
		/// ClearColor: 'Vec3' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IVec3 ClearColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RasterAmount: 'Float32' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Whiteshark.<br/>
		/// Default: 0.2 in Casablanca, Tunguska, Whiteshark.<br/>
		/// </remarks>
		float RasterAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagOverride0: 'UInt8' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		byte FieldFlagOverride0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 0 in Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceDisableFog: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: true in Pamplona.<br/>
		/// </remarks>
		bool ForceDisableFog
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
