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
	/// UIWarTableScreenAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIWarTableScreenAsset :
		IUILocalizedScreenAsset
	{
		/// <remarks>
		/// Agents: 'PlotFlagReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in DAI.<br/>
		/// </remarks>
		IPlotFlagReference Agents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Perks: 'PlotFlagReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in DAI.<br/>
		/// </remarks>
		IPlotFlagReference Perks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstOperationCompleted: 'PlotFlagReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in DAI.<br/>
		/// </remarks>
		IPlotFlagReference FirstOperationCompleted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Specialists: 'SpecialistCardUIData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ISpecialistCardUIData> Specialists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftMapInfo: 'MapBinaryChoiceInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Title: { StringId: 0 }, Description: { StringId: 0 }, ImageName: "", WarTableMapChoiceId: -1 } in DAI.<br/>
		/// </remarks>
		IMapBinaryChoiceInfo LeftMapInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightMapInfo: 'MapBinaryChoiceInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Title: { StringId: 0 }, Description: { StringId: 0 }, ImageName: "", WarTableMapChoiceId: -1 } in DAI.<br/>
		/// </remarks>
		IMapBinaryChoiceInfo RightMapInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
