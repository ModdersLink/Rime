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
	/// PlotSetFloatEntityData, declared in Contact, DAI, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Talladega.<br/>
	/// </remarks>
	public interface IPlotSetFloatEntityData :
		IAbstractCustomPlotEntityData
	{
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
		/// Value: 'Float32' in Contact, DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Talladega.<br/>
		/// Default: 0.0 in Contact, DAI, Talladega.<br/>
		/// </remarks>
		float Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
