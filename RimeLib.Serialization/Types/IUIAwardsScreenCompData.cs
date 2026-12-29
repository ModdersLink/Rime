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
	/// UIAwardsScreenCompData, declared in DAI, Havana, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIAwardsScreenCompData :
		IUIComponentData
	{
		/// <remarks>
		/// TrackableAwardRow: 'StatsCategoryBaseData[]' in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IStatsCategoryBaseData?> TrackableAwardRow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackableAwardCol: 'StatsCategoryBaseData[]' in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IStatsCategoryBaseData?> TrackableAwardCol
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
