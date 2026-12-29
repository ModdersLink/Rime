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
	/// AudioComponentData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IAudioComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// IsPlayer: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float IsPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotSoundActionList: 'SlotSoundActionList' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISlotSoundActionList? SlotSoundActionList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterId: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int FilterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputParameters: 'CString[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<string> InputParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatData: 'AudioCombatData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAudioCombatData? CombatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementData: 'AudioMovementData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAudioMovementData? MovementData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
