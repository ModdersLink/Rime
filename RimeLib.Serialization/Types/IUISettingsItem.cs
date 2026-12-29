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
	/// UISettingsItem, declared in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUISettingsItem
	{
		/// <summary>
		/// The type of UISettingsItem.Setting, which differs between games.
		/// </summary>
		/// <remarks>
		/// IProfileOptionData?: 'ProfileOptionData' from DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SettingUnion(IProfileOptionData?, IDataContainer?);

		/// <remarks>
		/// NameSid: 'CString' in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: "" in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		string NameSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartEndSymbols: 'UISettingSymbols' in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw, none in MOHW, Venice.<br/>
		/// Default: 2 in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		UISettingSymbols StartEndSymbols
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Setting: 'ProfileOptionData' in DAI, Havana, PVZGW1, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		SettingUnion Setting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
