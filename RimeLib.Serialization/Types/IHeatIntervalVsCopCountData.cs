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
	/// HeatIntervalVsCopCountData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Jupiter.<br/>
	/// </remarks>
	public interface IHeatIntervalVsCopCountData
	{
		/// <remarks>
		/// MinHeat: 'UInt32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 1 in Jupiter.<br/>
		/// </remarks>
		uint MinHeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeat: 'UInt32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 99 in Jupiter.<br/>
		/// </remarks>
		uint MaxHeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopCountHeatBased: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 1 in Jupiter.<br/>
		/// </remarks>
		int CopCountHeatBased
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopCountBreakdownDuringPursuit: 'CopPursuitBreakdown' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Basic: 0, Chaser: 0, Brute: 0, Aggressor: 0, AdvancedAggressor: 0 } in Jupiter.<br/>
		/// </remarks>
		ICopPursuitBreakdown CopCountBreakdownDuringPursuit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChanceOfSpawningRoamingCopHeatBased: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 25 in Jupiter.<br/>
		/// </remarks>
		int ChanceOfSpawningRoamingCopHeatBased
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumHelicopterSpawnInterval: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: -1.0 in Jupiter.<br/>
		/// </remarks>
		float MinimumHelicopterSpawnInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHelicoptersPerBubble: 'UInt32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 2 in Jupiter.<br/>
		/// </remarks>
		uint MaxHelicoptersPerBubble
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumRoadblockSpawnInterval: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: -1.0 in Jupiter.<br/>
		/// </remarks>
		float MinimumRoadblockSpawnInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeIntervalAfterSuccessfulEscapeBeforeTryingToSpawnCop: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 30.0 in Jupiter.<br/>
		/// </remarks>
		float TimeIntervalAfterSuccessfulEscapeBeforeTryingToSpawnCop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
