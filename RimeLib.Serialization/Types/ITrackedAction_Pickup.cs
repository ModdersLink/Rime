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
	/// TrackedAction_Pickup, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ITrackedAction_Pickup :
		ITrackedAction
	{
		/// <remarks>
		/// PickupSources: 'PickupSource[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<PickupSource> PickupSources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetValue: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// </remarks>
		float TargetValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackPickupsSpawnedByPlayer: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// </remarks>
		bool TrackPickupsSpawnedByPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
