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
	/// SoundsetPlotAction, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISoundsetPlotAction :
		IDataContainer
	{
		/// <remarks>
		/// ActionBeforeTrigger: 'PlotActionReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { ActionType: 0, ActionSchematic: null, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } } in Contact.<br/>
		/// </remarks>
		IPlotActionReference ActionBeforeTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionAfterTrigger: 'PlotActionReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { ActionType: 0, ActionSchematic: null, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } } in Contact.<br/>
		/// </remarks>
		IPlotActionReference ActionAfterTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
