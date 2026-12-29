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
	/// UIManageServerPresetsCompData, declared in DAI, Havana, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIManageServerPresetsCompData :
		IUIComponentData
	{
		/// <remarks>
		/// RspPresetSettingOverride: 'RspPresetPlatformSettingConstraints[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IRspPresetPlatformSettingConstraints> RspPresetSettingOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
