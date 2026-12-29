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
	/// AchievementUnlockCondition_Kills, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IAchievementUnlockCondition_Kills :
		IAchievementUnlockCondition
	{
		/// <remarks>
		/// IsValidEntityForKill: 'BoolProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBoolProvider? IsValidEntityForKill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumKills: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 1 in Beyond.<br/>
		/// </remarks>
		int NumKills
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageType: 'DamageTypeRef' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { DamageTypeId: 0 } in Beyond.<br/>
		/// </remarks>
		IDamageTypeRef DamageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GearType: 'GearType' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		GearType GearType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
