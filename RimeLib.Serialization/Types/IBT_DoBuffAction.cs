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
	/// BT_DoBuffAction, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBT_DoBuffAction :
		IBTTaskFunc
	{
		/// <remarks>
		/// GetBuffDataFromWeaponSlot: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int GetBuffDataFromWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Buff: 'BuffData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IBuffData? Buff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'EBTAction' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		EBTAction Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
