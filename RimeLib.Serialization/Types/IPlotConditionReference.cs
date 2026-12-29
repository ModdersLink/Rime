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
	/// PlotConditionReference, declared in Contact, DAI, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI, Talladega.<br/>
	/// </remarks>
	public interface IPlotConditionReference
	{
		/// <remarks>
		/// ConditionSchematic: 'ConditionLogicPrefabBlueprint' in Contact, DAI, Talladega.<br/>
		/// Flags: none in Contact, DAI, Talladega.<br/>
		/// </remarks>
		IConditionLogicPrefabBlueprint? ConditionSchematic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionExpression: 'PlotLogicExpression' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPlotLogicExpression? ConditionExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionType: 'PlotConditionType' in Contact, DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Talladega.<br/>
		/// Default: 0 in Contact, DAI, Talladega.<br/>
		/// </remarks>
		PlotConditionType ConditionType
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

		/// <remarks>
		/// DesiredValue: 'Boolean' in Contact, DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Talladega.<br/>
		/// Default: true in Contact, DAI, Talladega.<br/>
		/// </remarks>
		bool DesiredValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
