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
	/// DecoyEntityData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IDecoyEntityData :
		IExplosionPackEntityData
	{
		/// <remarks>
		/// DecoyData: 'DecoyData' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { MaxDecoyRange: 30.0, DecoyCount: 3, SpotCycleLength: 6.5, SpotCycleVariation: 1.5, SpottedDuration: 2.0, FiringDuration: 0.75, MoveCycleLength: 3.0, MoveCycleVariation: 0.5, MovementDuration: 1.4, MaxMovementSpeed: 10.0, MaxTurningSpeed: 90.0, DelayBeforeDecoy: 5.0 } in Havana.<br/>
		/// </remarks>
		IDecoyData DecoyData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
