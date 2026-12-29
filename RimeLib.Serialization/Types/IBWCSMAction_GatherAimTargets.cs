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
	/// BWCSMAction_GatherAimTargets, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_GatherAimTargets :
		IBWCSMAction
	{
		/// <remarks>
		/// LockingData: 'TargetLockingData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { TimeToLockTarget: null, AllowedTargets: null, MaxTargetDistance: 50.0, TimeToLoseTarget: 0.5, MaxLocksPerCharacter: 1, LimitLocksPerCharacter: false, CharactersOccludeRayCasts: true, LoseLocksOutsideArea: true, LoseAllLocksOnTargetAtOnce: true, LimitMaxTargets: false } in Morrison.<br/>
		/// </remarks>
		ITargetLockingData LockingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedAngles: 'Vec2' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 30.0, y: 20.0 } in Morrison.<br/>
		/// </remarks>
		IVec2 AllowedAngles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearLockedTargetsOnEnd: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ClearLockedTargetsOnEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
