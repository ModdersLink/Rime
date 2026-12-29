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
	/// CombatPositionPathDistanceScoreData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ICombatPositionPathDistanceScoreData :
		ICombatPositionCurveScoreData
	{
		/// <remarks>
		/// SearchParams: 'CombatPositionPathDistanceSearchParams' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { SearchDistUpperLimit: 50.0, SearchDistEuclidianScale: 5.0, SearchDistLowerLimit: 10.0 } in Beyond.<br/>
		/// </remarks>
		ICombatPositionPathDistanceSearchParams SearchParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecisePathCost: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool PrecisePathCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseNormalizedPathCost: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool UseNormalizedPathCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
