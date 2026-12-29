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
	/// PlotActionReference, declared in Contact, DAI, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI, Talladega.<br/>
	/// </remarks>
	public interface IPlotActionReference
	{
		/// <remarks>
		/// ActionType: 'PlotActionType' in Contact, DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Talladega.<br/>
		/// Default: 0 in Contact, DAI, Talladega.<br/>
		/// </remarks>
		PlotActionType ActionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionSchematic: 'ActionLogicPrefabBlueprint' in Contact, DAI, Talladega.<br/>
		/// Flags: none in Contact, DAI, Talladega.<br/>
		/// </remarks>
		IActionLogicPrefabBlueprint? ActionSchematic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlotFlagReference: 'PlotFlagReference' in Contact, DAI, Talladega.<br/>
		/// Flags: Blittable in Contact, DAI, Talladega.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in Contact, DAI, Talladega.<br/>
		/// </remarks>
		IPlotFlagReference PlotFlagReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
