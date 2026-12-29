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
	/// MeleeWeaponModifierData, declared in Casablanca, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IMeleeWeaponModifierData :
		IDataContainer
	{
		/// <remarks>
		/// Standing: 'MeleeModifierDirectionData' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston, Tunguska.<br/>
		/// Default: { Front: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Right: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Left: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Back: { KillDeadline: 3.0, MeleeEndDelay: 4.0 } } in Casablanca, Tunguska, { Back: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Front: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Right: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Left: { KillDeadline: 3.0, MeleeEndDelay: 4.0 } } in Kingston.<br/>
		/// </remarks>
		IMeleeModifierDirectionData Standing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Prone: 'MeleeModifierDirectionData' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston, Tunguska.<br/>
		/// Default: { Front: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Right: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Left: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Back: { KillDeadline: 3.0, MeleeEndDelay: 4.0 } } in Casablanca, Tunguska, { Back: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Front: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Right: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Left: { KillDeadline: 3.0, MeleeEndDelay: 4.0 } } in Kingston.<br/>
		/// </remarks>
		IMeleeModifierDirectionData Prone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDamageVictimOverTime: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool UseDamageVictimOverTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
