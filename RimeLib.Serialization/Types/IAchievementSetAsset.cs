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
	/// AchievementSetAsset, declared in Beyond, Incom, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IAchievementSetAsset :
		IAsset
	{
		/// <remarks>
		/// XB1Data: 'XB1Data' in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Default: { XB1ServiceConfigId: "", XB1TitleIdString: "", XB1TitleId: 0 } in Beyond, Morrison, { XB1TitleIdString: "", XB1TitleId: 0, XB1ServiceConfigId: "" } in Incom, { XB1TitleIdString: "", XB1TitleId: 0, XB1ServiceConfigId: "", XB1LiveIdOffset: 83 } in PVZGW3.<br/>
		/// </remarks>
		IXB1Data XB1Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteamData: 'SteamData' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { AutoGenPrefix: "ach", SteamSupported: false, AutoGenerateApiNames: true } in Beyond, { AutoGenPrefix: "ach", AutoGenerateApiNames: true, SteamSupported: false } in Morrison.<br/>
		/// </remarks>
		ISteamData SteamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginData: 'OriginData' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Secret: "", RequestTimeout: 10000, OriginSupported: false } in Beyond, Morrison.<br/>
		/// </remarks>
		IOriginData OriginData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AchievementGroups: 'AchievementGroupAsset[]' in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// </remarks>
		IList<IAchievementGroupAsset?> AchievementGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PCData: 'PCData' in Incom, PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3.<br/>
		/// Default: { Secret: "invalidSecret", RequestTimeout: 10000 } in Incom, PVZGW3.<br/>
		/// </remarks>
		IPCData PCData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
