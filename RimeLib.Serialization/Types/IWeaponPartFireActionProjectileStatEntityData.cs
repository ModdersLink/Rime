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
	/// WeaponPartFireActionProjectileStatEntityData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartFireActionProjectileStatEntityData :
		IWeaponPartFireActionBaseEntityData
	{
		/// <summary>
		/// The type of WeaponPartFireActionProjectileStatEntityData.ProjectileFireActionData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFireActionData_Projectile?: 'FireActionData_Projectile' from Beyond.<br/>
		/// IDylanFireActionData_Projectile?: 'DylanFireActionData_Projectile' from Morrison.<br/>
		/// </remarks>
		public union ProjectileFireActionDataUnion(IFireActionData_Projectile?, IDylanFireActionData_Projectile?);

		/// <remarks>
		/// ProjectileFireActionData: 'FireActionData_Projectile' in Beyond, 'DylanFireActionData_Projectile' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ProjectileFireActionDataUnion ProjectileFireActionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
