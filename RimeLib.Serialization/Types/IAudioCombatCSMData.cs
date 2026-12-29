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
	/// AudioCombatCSMData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IAudioCombatCSMData :
		IAudioCombatData
	{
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
	}
}
