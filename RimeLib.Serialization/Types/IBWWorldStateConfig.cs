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
	/// BWWorldStateConfig, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// Default of SystemSettings.Name: "BWWorldStateConfig" in DAI.<br/>
	/// </remarks>
	public interface IBWWorldStateConfig :
		ISystemSettings
	{
		/// <remarks>
		/// Sets: 'WorldStateSet[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IWorldStateSet?> Sets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateInitializedFlag: 'PlotFlagReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in DAI.<br/>
		/// </remarks>
		IPlotFlagReference StateInitializedFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
