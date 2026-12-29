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
	/// PerformanceModificationTuningItemData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IPerformanceModificationTuningItemData :
		ITuningItemData
	{
		/// <remarks>
		/// TuningConfig: 'GenericTuningConfigData' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IGenericTuningConfigData? TuningConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalAssetListIndex: 'UInt32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		uint GlobalAssetListIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
