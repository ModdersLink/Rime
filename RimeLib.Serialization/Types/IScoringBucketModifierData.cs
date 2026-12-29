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
	/// ScoringBucketModifierData, declared in Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Havana, PVZGW1, Tunguska, Warsaw, ValueType in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IScoringBucketModifierData
	{
		/// <remarks>
		/// Bucket: 'ScoringBucket' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ScoringBucket Bucket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modifier: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float Modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BucketToModify: 'ScoringBucketData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IScoringBucketData? BucketToModify
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierValueBucket: 'ScoringBucketData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IScoringBucketData? ModifierValueBucket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierMilestones: 'Float32[]' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<float> ModifierMilestones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
