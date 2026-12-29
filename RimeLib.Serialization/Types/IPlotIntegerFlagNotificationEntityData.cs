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
	/// PlotIntegerFlagNotificationEntityData, declared in Contact, DAI, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Talladega.<br/>
	/// </remarks>
	public interface IPlotIntegerFlagNotificationEntityData :
		IEntityData
	{
		/// <remarks>
		/// PlotFlag: 'PlotFlagReference' in Contact, DAI, Talladega.<br/>
		/// Flags: Blittable in Contact, DAI, Talladega.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in Contact, DAI, Talladega.<br/>
		/// </remarks>
		IPlotFlagReference PlotFlag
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
	}
}
