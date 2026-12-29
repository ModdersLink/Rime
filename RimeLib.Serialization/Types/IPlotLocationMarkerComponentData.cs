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
	/// PlotLocationMarkerComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IPlotLocationMarkerComponentData :
		ILocationMarkerComponentData
	{
		/// <remarks>
		/// DisplayCondition: 'PlotConditionReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { ConditionSchematic: null, ConditionExpression: null, ConditionType: 0, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } }, DesiredValue: true } in Contact.<br/>
		/// </remarks>
		IPlotConditionReference DisplayCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideCondition: 'PlotConditionReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { ConditionSchematic: null, ConditionExpression: null, ConditionType: 0, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } }, DesiredValue: true } in Contact.<br/>
		/// </remarks>
		IPlotConditionReference HideCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
