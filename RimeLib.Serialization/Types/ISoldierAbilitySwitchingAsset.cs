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
	/// SoldierAbilitySwitchingAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ISoldierAbilitySwitchingAsset :
		IAbilitySwitchingAsset
	{
		/// <remarks>
		/// WeaponSwitching: 'SoldierWeaponAbilitySwitchingData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ISoldierWeaponAbilitySwitchingData?> WeaponSwitching
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BasicAbilitySwitching: 'SoldierBasicPlayerAbilitySwitchingData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ISoldierBasicPlayerAbilitySwitchingData?> BasicAbilitySwitching
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleActionNext: 'EntryInputAction' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 899534898 in Glacier.<br/>
		/// </remarks>
		EntryInputAction CycleActionNext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleActionPrevious: 'EntryInputAction' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 899534898 in Glacier.<br/>
		/// </remarks>
		EntryInputAction CycleActionPrevious
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
