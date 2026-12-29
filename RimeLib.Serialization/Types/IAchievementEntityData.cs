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
	/// AchievementEntityData, declared in Beyond, Genesis, Incom, Morrison, PVZGW3, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Genesis, Incom, Morrison, PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface IAchievementEntityData :
		IEntityData
	{
		/// <remarks>
		/// AchievementRef: 'Achievement' in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// </remarks>
		IAchievement? AchievementRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// Default: 0 in Beyond, Incom, Morrison, PVZGW3.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AchievementAsset: 'AchievementData' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IAchievementData? AchievementAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
