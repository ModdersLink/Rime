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
	/// PresenceAchievementServiceData, declared in Casablanca, Contact, DAI, Excalibur, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Excalibur, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPresenceAchievementServiceData :
		IPresenceServiceData
	{
		/// <remarks>
		/// EnableSimplifiedAchievements: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool EnableSimplifiedAchievements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
