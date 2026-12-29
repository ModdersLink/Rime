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
	/// AttachableFlameEntityData, declared in Casablanca, Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IAttachableFlameEntityData :
		IProjectileEntityData
	{
		/// <remarks>
		/// Effect: 'EffectBlueprint' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IEffectBlueprint? Effect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalOffset: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 0.2 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float NormalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToLiveDeviation: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float TimeToLiveDeviation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageOverTime: 'DOTGiverComponentData' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IDOTGiverComponentData? DamageOverTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusiveRadius: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 1.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float ExclusiveRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAttachableInclination: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 180.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float MaxAttachableInclination
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachToCharacters: 'Boolean' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: true in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool AttachToCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachToVehicles: 'Boolean' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: true in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool AttachToVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeFriendlies: 'Boolean' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: false in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool ExcludeFriendlies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
