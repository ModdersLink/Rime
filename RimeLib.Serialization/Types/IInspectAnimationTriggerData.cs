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
	/// InspectAnimationTriggerData, declared in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, ValueType in DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IInspectAnimationTriggerData
	{
		/// <remarks>
		/// Animation: 'AntRef' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Warsaw, none in Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, DAI, Havana, PVZGW1, Tunguska, Warsaw, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef Animation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Probability: 'Float32' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.5 in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float Probability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
