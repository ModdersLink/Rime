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
	/// BWVec3VariableEntityData, declared in Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IBWVec3VariableEntityData :
		IBWVariableEntityBaseData
	{
		/// <remarks>
		/// InputValue: 'Vec3' in Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, DAI, Morrison.<br/>
		/// </remarks>
		IVec3 InputValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Morrison.<br/>
		/// Default: 2 in Contact, DAI, Morrison.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
