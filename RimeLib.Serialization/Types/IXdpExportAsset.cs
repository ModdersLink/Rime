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
	/// XdpExportAsset, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IXdpExportAsset :
		IAsset
	{
		/// <summary>
		/// The type of XdpExportAsset.ExportedAchievements, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IXdpAchievementData&gt;: 'XdpAchievementData[]' from Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// IList&lt;string&gt;: 'CString[]' from Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Warsaw.<br/>
		/// </remarks>
		public union ExportedAchievementsUnion(IList<IXdpAchievementData>, IList<string>);

		/// <remarks>
		/// ExportedAchievements: 'XdpAchievementData[]' in Casablanca, Incom, Tunguska, Walrus, Whiteshark, 'CString[]' in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Warsaw.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ExportedAchievementsUnion ExportedAchievements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExportedStats: 'XdpStatCodeData[]' in Casablanca, Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IXdpStatCodeData> ExportedStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerLevelProgression: 'Float32' in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Contact, DAI, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float PerLevelProgression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameProgressionStatCodeHash: 'UInt32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint GameProgressionStatCodeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameProgressionMaxValue: 'UInt32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 1 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint GameProgressionMaxValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
