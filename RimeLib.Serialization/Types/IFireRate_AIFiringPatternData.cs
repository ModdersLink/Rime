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
	/// FireRate_AIFiringPatternData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IFireRate_AIFiringPatternData :
		IDylanFireRateDataBase
	{
		/// <remarks>
		/// LatencyData: 'GameplayLatencyCounteractionData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IGameplayLatencyCounteractionData? LatencyData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PatternCollection: 'FiringPatternCollection' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFiringPatternCollection? PatternCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimDelay: 'Vec2' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec2 AimDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
