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
	/// WSMissileBarrageWeaponData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// Default of WSManualLockingWeaponData.AllowLockCancel: false in Incom, Walrus.<br/>
	/// </remarks>
	public interface IWSMissileBarrageWeaponData :
		IWSManualLockingWeaponData
	{
		/// <remarks>
		/// MaxTargets: 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 3 in Incom, Walrus.<br/>
		/// </remarks>
		int MaxTargets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
