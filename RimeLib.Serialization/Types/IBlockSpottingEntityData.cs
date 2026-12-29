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
	/// BlockSpottingEntityData, declared in Casablanca, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IBlockSpottingEntityData :
		ISpatialEntityData,
		IEntityData
	{
		/// <remarks>
		/// Radius: 'Float32' in Casablanca, Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 25.0 in Casablanca, 0.0 in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamToUnspot: 'TeamId' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		TeamId TeamToUnspot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveDuration: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 5.0 in Casablanca.<br/>
		/// </remarks>
		float ActiveDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialDelay: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float InitialDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnspotTime: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float UnspotTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateOnSpawn: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool ActivateOnSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnspotControllables: 'Boolean' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool UnspotControllables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldTransform: 'LinearTransform' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform WorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldPos: 'Vec3' in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston, { x: 0.0, y: 0.0, z: 0.0 } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 WorldPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoredSpottingTypeHashes: 'UInt32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<uint> IgnoredSpottingTypeHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusiveForSpottingTypeHashes: 'UInt32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<uint> ExclusiveForSpottingTypeHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnerPlayerId: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		int OwnerPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockLocking: 'Boolean' in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: false in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool BlockLocking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: false in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSpotting: 'Boolean' in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: false in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool BlockSpotting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingRadius: 'Float32' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 25.0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float BlockingRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LifeTime: 'Float32' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 5.0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float LifeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 1 in Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
