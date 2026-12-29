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
	/// WeaponPartFireActionProjectileStatEntityDataTemplate, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartFireActionProjectileStatEntityDataTemplate :
		ITemplate
	{
		/// <summary>
		/// The type of WeaponPartFireActionProjectileStatEntityDataTemplate.ProjectileFireActionData, which differs between games.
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

		/// <remarks>
		/// HasProjectileFireActionData: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasProjectileFireActionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
