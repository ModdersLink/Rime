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
	/// PlotIncrementIntegerBaseEntityData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IPlotIncrementIntegerBaseEntityData :
		IAbstractCustomPlotEntityData
	{
		/// <remarks>
		/// PlotFlagReference: 'PlotFlagReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in Contact, DAI.<br/>
		/// </remarks>
		IPlotFlagReference PlotFlagReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
