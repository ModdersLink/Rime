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
	/// NFSTrafficVehicleItemData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of GstItemData.BuyPrice: 0 in Excalibur.<br/>
	/// Default of GstItemData.SellPrice: 0 in Excalibur.<br/>
	/// Default of GstItemData.Sellable: false in Excalibur.<br/>
	/// Default of GstItemData.Purchasable: false in Excalibur.<br/>
	/// </remarks>
	public interface INFSTrafficVehicleItemData :
		INFSControllableItemData
	{
		/// <remarks>
		/// HornSoundPatchConfig: 'SoundPatchConfigurationAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ISoundPatchConfigurationAsset? HornSoundPatchConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PaletteEntries: 'TrafficColorPaletteEntry[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ITrafficColorPaletteEntry> PaletteEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassbySoundPatchConfig: 'LegacyBaseSoundAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ILegacyBaseSoundAsset? PassbySoundPatchConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineSoundPatchConfig: 'SoundPatchConfigurationAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ISoundPatchConfigurationAsset? EngineSoundPatchConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsData: 'BaseNFSTrafficVehicleItemPhysicsData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IBaseNFSTrafficVehicleItemPhysicsData? PhysicsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageData: 'BaseNFSTrafficVehicleItemDamageData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IBaseNFSTrafficVehicleItemDamageData? DamageData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WheelsSoundPatchConfig: 'SoundPatchConfigurationAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ISoundPatchConfigurationAsset? WheelsSoundPatchConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
