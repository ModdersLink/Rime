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
	/// SoundLabelAmbienceAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ISoundLabelAmbienceAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// WeatherStates: 'SoundLabelAmbienceWeatherState[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ISoundLabelAmbienceWeatherState?> WeatherStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cells: 'SoundLabelAmbienceGridCellData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ISoundLabelAmbienceGridCellData?> Cells
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
