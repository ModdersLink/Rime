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
	/// UIDetailedServerInfoCompData, declared in Havana, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIDetailedServerInfoCompData :
		IUIComponentData
	{
		/// <remarks>
		/// Settings: 'ServerInfoSetting[]' in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IServerInfoSetting> Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
