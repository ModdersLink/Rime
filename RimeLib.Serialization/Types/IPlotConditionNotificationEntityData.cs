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
	/// PlotConditionNotificationEntityData, declared in Contact, DAI, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Talladega.<br/>
	/// </remarks>
	public interface IPlotConditionNotificationEntityData :
		IEntityData
	{
		/// <remarks>
		/// PlotConditions: 'PlotConditionReference[]' in Contact, DAI, Talladega.<br/>
		/// Flags: none in Contact, DAI, Talladega.<br/>
		/// </remarks>
		IList<IPlotConditionReference> PlotConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerOnValueChange: 'Boolean' in Contact, DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Talladega.<br/>
		/// Default: true in Contact, DAI, Talladega.<br/>
		/// </remarks>
		bool TriggerOnValueChange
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
