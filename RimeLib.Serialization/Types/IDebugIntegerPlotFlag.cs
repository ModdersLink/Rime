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
	/// DebugIntegerPlotFlag, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IDebugIntegerPlotFlag :
		IDataContainer
	{
		/// <remarks>
		/// Source: 'PlotFlagReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in Contact.<br/>
		/// </remarks>
		IPlotFlagReference Source
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'PlotFlagReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in Contact.<br/>
		/// </remarks>
		IPlotFlagReference Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
