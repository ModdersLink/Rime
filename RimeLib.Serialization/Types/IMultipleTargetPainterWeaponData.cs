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
	/// MultipleTargetPainterWeaponData, declared in Casablanca, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IMultipleTargetPainterWeaponData :
		IBFWeaponData,
		IWeaponData
	{
		/// <remarks>
		/// TimeObjectIsPainted: 'Float32' in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// Default: 15.0 in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float TimeObjectIsPainted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottingBehavior: 'SpottingType' in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, none in Venice.<br/>
		/// Default: 2 in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		SpottingType SpottingBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeObjectIsSpotted: 'Float32' in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// Default: 30.0 in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float TimeObjectIsSpotted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Range: 'Float32' in Casablanca, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 1000.0 in Casablanca, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float Range
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Angle: 'Float32' in Casablanca, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: 15.0 in Casablanca, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float Angle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLaserPainting: 'Boolean' in Casablanca, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool UseLaserPainting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSpotting: 'Boolean' in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, Kingston, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool UseSpotting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockingTypes: 'LockingTypeData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ILockingTypeData?> LockingTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Affectors: 'LaserPainterAffectorInfo[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ILaserPainterAffectorInfo> Affectors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
