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
	/// MoverComponentSpawnData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IMoverComponentSpawnData :
		IExtraSpawnData
	{
		/// <remarks>
		/// ReplacementMoverTune: 'MoverTune' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMoverTune? ReplacementMoverTune
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplacementRadiusData: 'RadiusData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IRadiusData? ReplacementRadiusData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
