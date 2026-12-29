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
	/// BoostData, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBoostData :
		ITemporalConsumableData,
		IAsset
	{
		/// <remarks>
		/// ScoreModifier: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Havana, PVZGW1, 0.0 in Tunguska, Warsaw.<br/>
		/// </remarks>
		float ScoreModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoringBucketModifiers: 'ScoringBucketModifierData[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IScoringBucketModifierData> ScoringBucketModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatEventModifier: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float StatEventModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatEvents: 'StatEvent[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<StatEvent> StatEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReputationModifier: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.0 in Havana.<br/>
		/// </remarks>
		float ReputationModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// kitData: 'BoostKitData[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IBoostKitData> kitData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Key: 'CString' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		new string Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Identifier: 'UInt32' in PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Warsaw.<br/>
		/// </remarks>
		new uint Identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayPersistingActivationsUntilStatsUpload: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		new bool DelayPersistingActivationsUntilStatsUpload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimePeriod: 'Int32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0 in Tunguska.<br/>
		/// </remarks>
		new int TimePeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
