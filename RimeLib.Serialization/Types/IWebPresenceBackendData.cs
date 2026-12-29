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
	/// WebPresenceBackendData, declared in DAI, Excalibur, Genesis, Havana, MOHW, NFS12, PVZGW1, Roboto, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Excalibur, Genesis, Havana, MOHW, NFS12, PVZGW1, Roboto, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IWebPresenceBackendData :
		IPresenceBackendData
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
		/// ApiUrl: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string ApiUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameName: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string GameName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
