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
	/// AmbientEnvironmentEntityData, declared in Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IAmbientEnvironmentEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of AmbientEnvironmentEntityData.Condition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolProvider?: 'BoolProvider' from Contact, Morrison.<br/>
		/// IPlotConditionReference: 'PlotConditionReference' from DAI.<br/>
		/// </remarks>
		public union ConditionUnion(IBoolProvider?, IPlotConditionReference);

		/// <remarks>
		/// Condition: 'BoolProvider' in Contact, Morrison, 'PlotConditionReference' in DAI.<br/>
		/// Flags: none in Contact, DAI, Morrison.<br/>
		/// Default: { ConditionSchematic: null, ConditionType: 0, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } }, DesiredValue: true } in DAI.<br/>
		/// </remarks>
		ConditionUnion Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Morrison.<br/>
		/// Default: true in Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
