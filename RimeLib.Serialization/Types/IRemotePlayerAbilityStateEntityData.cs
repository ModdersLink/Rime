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
	/// RemotePlayerAbilityStateEntityData, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// Default of PlayerAbilityStateEntityData.TrackOwnersPlayer: false in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IRemotePlayerAbilityStateEntityData :
		IPlayerAbilityStateEntityData
	{
		/// <remarks>
		/// TrackMode: 'PlayerAbilityStateTrackMode' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		PlayerAbilityStateTrackMode TrackMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearControllableOnExit: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool ClearControllableOnExit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllableType: 'QueryResultControllableType' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2 in Glacier, Kingston.<br/>
		/// </remarks>
		QueryResultControllableType ControllableType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
