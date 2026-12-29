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
	/// WeaponLockingControllerModifier, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IWeaponLockingControllerModifier :
		IWeaponModifierDynamicBase
	{
		/// <remarks>
		/// LockingController: 'LockingControllerData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ILockingControllerData? LockingController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryLockingController: 'LockingControllerData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILockingControllerData? SecondaryLockingController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockingControllerV2: 'WeaponLockingControllerV2Data' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IWeaponLockingControllerV2Data? LockingControllerV2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponLockingControllerModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponLockingControllerModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
