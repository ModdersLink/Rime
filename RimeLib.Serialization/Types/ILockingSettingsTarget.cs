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
	/// LockingSettingsTarget, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ILockingSettingsTarget :
		IDataContainer
	{
		/// <remarks>
		/// LockingTypes: 'LockingTypeData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ILockingTypeData?> LockingTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BasicSettings: 'LockingSettingsTargetBasic' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILockingSettingsTargetBasic? BasicSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedSettings: 'LockingSettingsTargetAdvanced' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { AngleConstant: 50.0, Sensitivity: 0.0, DistanceConstant: 50.0, IgnoreHeigthLockDistance: false, CheckTargetLockStrengthOnRaycast: false, NormalizeConstantWeights: false } in Glacier.<br/>
		/// </remarks>
		ILockingSettingsTargetAdvanced AdvancedSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockingSettingsTargetAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt LockingSettingsTargetAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
