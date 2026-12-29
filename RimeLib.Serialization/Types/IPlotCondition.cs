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
	/// PlotCondition, declared in Contact, DAI, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Talladega.<br/>
	/// </remarks>
	public interface IPlotCondition :
		IPlotConditionBase,
		IDataContainer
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
	}
}
