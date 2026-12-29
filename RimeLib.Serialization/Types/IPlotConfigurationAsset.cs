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
	/// PlotConfigurationAsset, declared in Contact, DAI, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Talladega.<br/>
	/// </remarks>
	public interface IPlotConfigurationAsset :
		IAsset
	{
		/// <remarks>
		/// PlotFlagsDefaultValues: 'PlotFlagsDefaultValues' in Contact, DAI, Talladega.<br/>
		/// Flags: none in Contact, DAI, Talladega.<br/>
		/// </remarks>
		IPlotFlagsDefaultValues? PlotFlagsDefaultValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewGamePlusPlotFlags: 'PlotFlagReference[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IPlotFlagReference> NewGamePlusPlotFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
