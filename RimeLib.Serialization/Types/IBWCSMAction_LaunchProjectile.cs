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
	/// BWCSMAction_LaunchProjectile, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_LaunchProjectile :
		IBWCSMAction
	{
		/// <remarks>
		/// ProjectileData: 'MeshProjectileEntityData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMeshProjectileEntityData? ProjectileData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackRoll: 'Delegate_bool' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { TargetScript: null, arguments: null, DefaultValue: false } in DAI.<br/>
		/// </remarks>
		IDelegate_bool AttackRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
