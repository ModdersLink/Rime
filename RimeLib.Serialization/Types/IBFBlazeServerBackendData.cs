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
	/// BFBlazeServerBackendData, declared in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBFBlazeServerBackendData :
		IBlazeServerBackendData
	{
		/// <remarks>
		/// BattlelogConfiguration: 'BattlelogConfigData' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IBattlelogConfigData? BattlelogConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateGameTemplateName: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "resettable" in Kingston.<br/>
		/// </remarks>
		new string CreateGameTemplateName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
