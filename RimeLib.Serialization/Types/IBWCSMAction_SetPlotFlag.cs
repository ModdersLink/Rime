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
	/// BWCSMAction_SetPlotFlag, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_SetPlotFlag :
		IBWCSMAction
	{
		/// <remarks>
		/// PlotFlagReference: 'PlotFlagReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in DAI.<br/>
		/// </remarks>
		IPlotFlagReference PlotFlagReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Clear: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool Clear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
