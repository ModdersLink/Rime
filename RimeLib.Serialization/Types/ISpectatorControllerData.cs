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
	/// SpectatorControllerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of TrackableControllerData.TrackableBoneName: "" in Contact.<br/>
	/// </remarks>
	public interface ISpectatorControllerData :
		ITrackableControllerData
	{
		/// <remarks>
		/// TrackableSwitchBlackboardElement: 'BlackboardElementQuery' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementQuery? TrackableSwitchBlackboardElement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyTrackHumanPlayers: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool OnlyTrackHumanPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
