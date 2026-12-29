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
	/// UISettingsGroup, declared in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUISettingsGroup
	{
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
		/// ScreenColumn: 'Int32' in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 1 in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		int ScreenColumn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SettingsItems: 'UISettingsItem[]' in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IUISettingsItem> SettingsItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
