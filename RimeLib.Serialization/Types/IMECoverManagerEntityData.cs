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
	/// MECoverManagerEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of CoverManagerEntityData.DynamicObstacleBlockageFlags: 0 in Contact.<br/>
	/// </remarks>
	public interface IMECoverManagerEntityData :
		ICoverManagerEntityData
	{
		/// <remarks>
		/// CoverHeatmap: 'CoverHeatmap' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { SoldierHeatmapCoverSelectionStrategy: null, CoverHeatmapCoverSelectionStrategy: null } in Contact.<br/>
		/// </remarks>
		ICoverHeatmap CoverHeatmap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
