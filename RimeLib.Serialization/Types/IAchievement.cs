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
	/// Achievement, declared in Beyond, Incom, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IAchievement :
		IDataContainer
	{
		/// <summary>
		/// The type of Achievement.XboxOneData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IXBAchievementSettings: 'XBAchievementSettings' from Beyond, Morrison.<br/>
		/// IXB1AchievementSettings?: 'XB1AchievementSettings' from Incom, PVZGW3.<br/>
		/// </remarks>
		public union XboxOneDataUnion(IXBAchievementSettings, IXB1AchievementSettings?);

		/// <summary>
		/// The type of Achievement.PS4Data, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISonyTrophySettings: 'SonyTrophySettings' from Beyond, Morrison.<br/>
		/// IPS4TrophySettings?: 'PS4TrophySettings' from Incom, PVZGW3.<br/>
		/// </remarks>
		public union PS4DataUnion(ISonyTrophySettings, IPS4TrophySettings?);

		/// <remarks>
		/// SteamData: 'SteamAchievementSettings' in Beyond, Incom, Morrison.<br/>
		/// Flags: none in Beyond, Incom, Morrison.<br/>
		/// Default: { SteamApiName: "" } in Morrison.<br/>
		/// </remarks>
		ISteamAchievementSettings SteamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Title: 'CString' in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Default: "" in Incom, Morrison, PVZGW3.<br/>
		/// </remarks>
		string Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XboxOneData: 'XBAchievementSettings' in Beyond, Morrison, 'XB1AchievementSettings' in Incom, PVZGW3.<br/>
		/// Flags: none in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Default: { Code: "" } in Morrison.<br/>
		/// </remarks>
		XboxOneDataUnion XboxOneData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XBSXData: 'XBAchievementSettings' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Code: "" } in Morrison.<br/>
		/// </remarks>
		IXBAchievementSettings XBSXData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginData: 'OriginAchievementSettings' in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Flags: Blittable in Beyond, Morrison, none in Incom, PVZGW3.<br/>
		/// Default: { OriginAchievementId: 0 } in Morrison.<br/>
		/// </remarks>
		IOriginAchievementSettings OriginData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS4Data: 'SonyTrophySettings' in Beyond, Morrison, 'PS4TrophySettings' in Incom, PVZGW3.<br/>
		/// Flags: Blittable in Beyond, Morrison, none in Incom, PVZGW3.<br/>
		/// Default: { TrophyId: 0 } in Morrison.<br/>
		/// </remarks>
		PS4DataUnion PS4Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AchievementId: 'UInt32' in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Default: 0 in Incom, Morrison, PVZGW3.<br/>
		/// </remarks>
		uint AchievementId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS5Data: 'SonyTrophySettings' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { TrophyId: 0 } in Morrison.<br/>
		/// </remarks>
		ISonyTrophySettings PS5Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'Int32' in Incom, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3.<br/>
		/// Default: 0 in Incom, PVZGW3.<br/>
		/// </remarks>
		int Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
