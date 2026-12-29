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
	/// AwardAchievementData, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of AwardData.Group: 16 in Casablanca, 11 in Glacier, Kingston, 10 in Tunguska.<br/>
	/// Default of AbstractAwardData.AwardGroup: 1 in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAwardAchievementData :
		IAwardData
	{
		/// <remarks>
		/// CompletionValue: 'UInt32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint CompletionValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AchievementId: 'UInt16' in Casablanca, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ushort AchievementId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CounterAsProgressionSource: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool CounterAsProgressionSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XboxSpecific: 'XboxAchievementSettings' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { CompletionValue: 0 } in Contact.<br/>
		/// </remarks>
		IXboxAchievementSettings XboxSpecific
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XboneSpecific: 'XboneAchievementSettings' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { CompletionValue: 0 } in DAI.<br/>
		/// </remarks>
		IXboneAchievementSettings XboneSpecific
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// achievementId: 'UInt16' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		ushort achievementId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DurangoSpecific: 'DurangoAchievementSettings' in Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: { CompletionValue: 0 } in Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		IDurangoAchievementSettings DurangoSpecific
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Achievement: 'Achievement' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IAchievement? Achievement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledInRanked: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool EnabledInRanked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledInUnranked: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool EnabledInUnranked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
