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
	/// NosTuningItemData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// Default of RaceItemData.AllowItemTypeDuplicates: false in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface INosTuningItemData :
		IPerformanceModificationTuningItemData,
		IPerformanceModificationItemData
	{
		/// <remarks>
		/// NOSBuildupConfig: 'RaceVehicleNOSBuildupConfigData' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IRaceVehicleNOSBuildupConfigData? NOSBuildupConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NOSUpgradeIndex: 'UInt32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		uint NOSUpgradeIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NosTuning: 'NosTuningConfigData' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		INosTuningConfigData? NosTuning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalAssetListIndex: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		new uint GlobalAssetListIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NosSetting: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 5 in Genesis.<br/>
		/// </remarks>
		uint NosSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Audio: 'NosTuningItemAudioData' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { NosIndex: 0 } in Genesis, Roboto.<br/>
		/// </remarks>
		INosTuningItemAudioData Audio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
