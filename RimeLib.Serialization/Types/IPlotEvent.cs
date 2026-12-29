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
	/// PlotEvent, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IPlotEvent :
		IDataContainer
	{
		/// <remarks>
		/// Event: 'ItemEvent' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		ItemEvent Event
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlotFlag: 'PlotActionReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { ActionType: 0, ActionSchematic: null, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } } in DAI.<br/>
		/// </remarks>
		IPlotActionReference PlotFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
