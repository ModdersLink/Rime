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
	/// BFUIMinimapPlayerViewEntityData, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IBFUIMinimapPlayerViewEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of BFUIMinimapPlayerViewEntityData.Player, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBFUIPlayerObject?: 'BFUIPlayerObject' from Casablanca, Kingston, Tunguska.<br/>
		/// IBFPlayerObject?: 'BFPlayerObject' from Glacier.<br/>
		/// </remarks>
		public union PlayerUnion(IBFUIPlayerObject?, IBFPlayerObject?);

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Player: 'BFUIPlayerObject' in Casablanca, Kingston, Tunguska, 'BFPlayerObject' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		PlayerUnion Player
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
