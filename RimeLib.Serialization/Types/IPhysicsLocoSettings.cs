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
	/// PhysicsLocoSettings, declared in Casablanca, Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IPhysicsLocoSettings :
		IAsset,
		IDataContainer
	{
		/// <summary>
		/// The type of PhysicsLocoSettings.TrackTargetSettings, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAITrackTargetSettings?: 'AITrackTargetSettings' from Casablanca.<br/>
		/// ITrackTargetSettings?: 'TrackTargetSettings' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union TrackTargetSettingsUnion(IAITrackTargetSettings?, ITrackTargetSettings?);

		/// <remarks>
		/// Mass: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 100.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float Mass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WalkSpeed: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 1.5 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float WalkSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunSpeed: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 3.5 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float RunSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrafeRunSpeed: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 3.5 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float StrafeRunSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackwardRunSpeed: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 3.5 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float BackwardRunSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintMultiplier: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 1.34 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float SprintMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackTargetSettings: 'AITrackTargetSettings' in Casablanca, 'TrackTargetSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		TrackTargetSettingsUnion TrackTargetSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDirectionalRunSpeedBlending: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool UseDirectionalRunSpeedBlending
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
