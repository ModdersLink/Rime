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
	/// VehicleProgressionData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur.<br/>
	/// </remarks>
	public interface IVehicleProgressionData
	{
		/// <remarks>
		/// Unlock: 'UnlockAssetBase' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IUnlockAssetBase? Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockedVehicles: 'RaceItemData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IRaceItemData?> UnlockedVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
