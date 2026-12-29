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
	/// PathFollowingComponentData, declared in Beyond, Casablanca, Contact, DAI, Havana, Incom, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Havana, Incom, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPathFollowingComponentData :
		IGameComponentData,
		IPathFollowingComponentBaseData,
		IComponentData
	{
		/// <remarks>
		/// UpdatePathAtDistancePercent: 'Float32' in Casablanca, DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 25.0 in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new float UpdatePathAtDistancePercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreferredPathfindingIndex: 'UInt32' in Casablanca, DAI, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, DAI, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new uint PreferredPathfindingIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternatePathfindingIndices: 'UInt32[]' in Casablanca, DAI, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, DAI, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new IList<uint> AlternatePathfindingIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementCorridorRadius: 'Float32' in Casablanca, DAI, Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new float MovementCorridorRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreferredPathfindingLayer: 'PathfindingLayer' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		PathfindingLayer PreferredPathfindingLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternatePathfindingLayers: 'PathfindingLayer[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<PathfindingLayer> AlternatePathfindingLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathSharingPenalty: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.0 in Whiteshark.<br/>
		/// </remarks>
		float PathSharingPenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPathSharingPenalty: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 2.0 in Whiteshark.<br/>
		/// </remarks>
		float MaxPathSharingPenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkUsageFlags: 'UInt32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 4294967295 in Whiteshark.<br/>
		/// </remarks>
		uint LinkUsageFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
