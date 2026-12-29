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
	/// DylanSeekingTargetFinderData_BeaconSeeker, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// Default of BWProjectileSeekingTargetFinderData.FilterDead: true in Morrison.<br/>
	/// </remarks>
	public interface IDylanSeekingTargetFinderData_BeaconSeeker :
		IBWProjectileSeekingTargetFinderData
	{
		/// <remarks>
		/// SeekableGameEffect: 'GameEffectBlueprintReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { GameEffectBlueprint: null } in Morrison.<br/>
		/// </remarks>
		IGameEffectBlueprintReference SeekableGameEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeekFilter: 'SeekToBeaconFilter' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		SeekToBeaconFilter SeekFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSeekDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 100.0 in Morrison.<br/>
		/// </remarks>
		float MaxSeekDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeaconSeekType: 'SeekType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		SeekType BeaconSeekType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeaconType: 'SeekableBeaconType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		SeekableBeaconType BeaconType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
