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
	/// BFAutoPlayerAttackObjectiveEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFAutoPlayerAttackObjectiveEntityData :
		IAutoPlayerObjectiveEntityData
	{
		/// <remarks>
		/// TargetPlayer: 'QueryEntityResult' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { QueryEntityResultUniquID: 0, unused: 0 } in Glacier.<br/>
		/// </remarks>
		IQueryEntityResult TargetPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weapon: 'WeaponSelection' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 6 in Glacier.<br/>
		/// </remarks>
		WeaponSelection Weapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPlayerId: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		int TargetPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
