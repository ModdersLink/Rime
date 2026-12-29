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
	/// PVZUISettingsItem, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZUISettingsItem
	{
		/// <remarks>
		/// NameSid: 'CString' in PVZGW1, PVZGW2.<br/>
		/// Flags: LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: "" in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		string NameSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartEndSymbols: 'PVZUISettingSymbols' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 2 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		PVZUISettingSymbols StartEndSymbols
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Setting: 'ProfileOptionData' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IProfileOptionData? Setting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
