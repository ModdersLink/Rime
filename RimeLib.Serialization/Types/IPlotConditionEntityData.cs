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
	/// PlotConditionEntityData, declared in Contact, DAI, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Talladega.<br/>
	/// </remarks>
	public interface IPlotConditionEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1 in Contact.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Condition: 'PlotConditionReference' in Contact, DAI, Talladega.<br/>
		/// Flags: none in Contact, DAI, Talladega.<br/>
		/// Default: { ConditionSchematic: null, ConditionExpression: null, ConditionType: 0, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } }, DesiredValue: true } in Contact, { ConditionSchematic: null, ConditionType: 0, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } }, DesiredValue: true } in DAI, { ConditionSchematic: null, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } }, ConditionType: 0, DesiredValue: true } in Talladega.<br/>
		/// </remarks>
		IPlotConditionReference Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckOnStart: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool CheckOnStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
