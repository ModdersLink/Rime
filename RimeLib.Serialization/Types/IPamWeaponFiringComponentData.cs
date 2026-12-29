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
	/// PamWeaponFiringComponentData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamWeaponFiringComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Realm: 'Realm' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIProjectile: 'BulletEntityData' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IBulletEntityData? AIProjectile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
