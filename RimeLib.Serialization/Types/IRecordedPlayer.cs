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
	/// RecordedPlayer, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IRecordedPlayer
	{
		/// <remarks>
		/// SoldierSpawnInfo: 'SpawnInfo' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, AngularVelocity: { X: 0.0, Y: 0.0, Z: 0.0 }, LinearVelocity: { X: 0.0, Y: 0.0, Z: 0.0 }, VisualUnlocks: null, Abilities: null, CurrentPose: 0, EntryId: -1, Id: 0, Health: 0.0, TeamId: 0 } in Glacier, { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, AngularVelocity: { X: 0.0, Y: 0.0, Z: 0.0 }, LinearVelocity: { X: 0.0, Y: 0.0, Z: 0.0 }, Abilities: null, VisualUnlocks: null, Id: 0, EntryId: -1, CurrentPose: 0, TeamId: 0, Health: 0.0 } in Kingston.<br/>
		/// </remarks>
		ISpawnInfo SoldierSpawnInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleSpawnInfo: 'SpawnInfo' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, AngularVelocity: { X: 0.0, Y: 0.0, Z: 0.0 }, LinearVelocity: { X: 0.0, Y: 0.0, Z: 0.0 }, VisualUnlocks: null, Abilities: null, CurrentPose: 0, EntryId: -1, Id: 0, Health: 0.0, TeamId: 0 } in Glacier, { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, AngularVelocity: { X: 0.0, Y: 0.0, Z: 0.0 }, LinearVelocity: { X: 0.0, Y: 0.0, Z: 0.0 }, Abilities: null, VisualUnlocks: null, Id: 0, EntryId: -1, CurrentPose: 0, TeamId: 0, Health: 0.0 } in Kingston.<br/>
		/// </remarks>
		ISpawnInfo VehicleSpawnInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Intents: 'PlayerIntents' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IPlayerIntents? Intents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerName: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string PlayerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Squad: 'SquadId' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 129 in Glacier.<br/>
		/// </remarks>
		SquadId Squad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaybackMode: 'RecordMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		RecordMode PlaybackMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeOffset: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float TimeOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
