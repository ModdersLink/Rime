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
	/// ExecutePlotActionReward, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IExecutePlotActionReward :
		IMECQuestReward
	{
		/// <remarks>
		/// Action: 'PlotActionReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { ActionType: 0, ActionSchematic: null, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } } in Contact.<br/>
		/// </remarks>
		IPlotActionReference Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
