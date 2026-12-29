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
	/// AchievementData, declared in Excalibur, Genesis, Glacier, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Glacier, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IAchievementData :
		IDataContainerPolicyAsset,
		IDataContainer,
		IAsset
	{
		/// <remarks>
		/// XboxData: 'AchievementData_Xbox' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: { InAppCode: "", RewardType: 0, XdpID: -1, AchievementId: 0, GamerScore: 0, IsChallenge: false } in Excalibur, { GamerScore: 0, InAppCode: "", XdpID: -1, RewardType: 0, IsChallenge: false } in Genesis, { GamerScore: 0, Icon: null } in Jupiter, { RewardType: 0, InAppCode: "", XdpID: -1, GamerScore: 0, IsChallenge: false } in Roboto.<br/>
		/// </remarks>
		IAchievementData_Xbox XboxData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameStringId: 'CString' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string NameStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptionStringId: 'CString' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string DescriptionStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HowToStringId: 'CString' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string HowToStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockedStringId: 'CString' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		string UnlockedStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaystationData: 'AchievementData_Playstation' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, none in Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { TrophyLevel: 0, AchievementId: 0, IsPlatinumLinked: true } in Excalibur, { TrophyLevel: 0, IsPlatinumLinked: true } in Genesis, Roboto, { TrophyLevel: 0, Icon: null, IsPlatinumLinked: true } in Jupiter.<br/>
		/// </remarks>
		IAchievementData_Playstation PlaystationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginData: 'AchievementData_Origin' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { AchievementId: 0, XpPoints: 0 } in Excalibur, { XpPoints: 0 } in Genesis, Roboto.<br/>
		/// </remarks>
		IAchievementData_Origin OriginData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platform: 'EAchievementPlatform' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		EAchievementPlatform Platform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalProgressionPoints: 'Int32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		int TotalProgressionPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsHidden: 'Boolean' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: false in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		bool IsHidden
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasProgression: 'Boolean' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: false in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		bool HasProgression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteamAchievement: 'SteamAchievement' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISteamAchievement? SteamAchievement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
