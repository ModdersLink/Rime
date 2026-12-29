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
	/// AudioComponentSpawnData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IAudioComponentSpawnData :
		IDataContainer
	{
		/// <remarks>
		/// MovementData: 'AudioMovementData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAudioMovementData? MovementData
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
		/// SlotSoundActionList: 'SlotSoundActionList' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISlotSoundActionList? SlotSoundActionList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
