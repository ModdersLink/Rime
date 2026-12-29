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
	/// BWTransformVariableEntityData, declared in Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IBWTransformVariableEntityData :
		IBWVariableEntityBaseData
	{
		/// <remarks>
		/// InputValue: 'LinearTransform' in Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI, Morrison.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Contact, DAI, Morrison.<br/>
		/// </remarks>
		ILinearTransform InputValue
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
