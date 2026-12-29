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
	/// CoverQueryData, declared in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ICoverQueryData :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// SelectionData: 'CoverSelectData' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		ICoverSelectData? SelectionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidationData: 'CoverValidateData' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		ICoverValidateData? ValidationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineOfFireScore: 'Float32' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float LineOfFireScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTargetDistanceForRejectedByLineOfFire: 'Float32' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 3.0 in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxTargetDistanceForRejectedByLineOfFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationScore: 'Float32' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float NavigationScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathfindingScore: 'Float32' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float PathfindingScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToTarget: 'Float32[]' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<float> DistanceToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathfindingThresholds: 'Float32[]' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<float> PathfindingThresholds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPathfindingThreshold: 'Float32' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 1.5 in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DefaultPathfindingThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathfindingLowerLimit: 'Float32' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 10.0 in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float PathfindingLowerLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRejectedTime: 'Float32' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 15.0 in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxRejectedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCountForSecondaryFilter: 'Int32' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 5 in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int MinCountForSecondaryFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpatialFilter: 'CoverQuerySpatialBase' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ICoverQuerySpatialBase? SpatialFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondarySpatialFilter: 'CoverQuerySpatialBase' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ICoverQuerySpatialBase? SecondarySpatialFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scores: 'CoverQueryScoreBase[]' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<ICoverQueryScoreBase?> Scores
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeScores: 'CoverQueryScoreRuntime[]' in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<ICoverQueryScoreRuntime> RuntimeScores
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
