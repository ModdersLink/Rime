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
	/// SoundAssetSwitchEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ISoundAssetSwitchEntityData :
		ISoundAssetProviderEntityData
	{
		/// <summary>
		/// The type of SoundAssetSwitchEntityData.Assets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ILegacyBaseSoundAsset?&gt;: 'LegacyBaseSoundAsset[]' from Excalibur, Roboto.<br/>
		/// IList&lt;ISoundAsset?&gt;: 'SoundAsset[]' from Genesis.<br/>
		/// </remarks>
		public union AssetsUnion(IList<ILegacyBaseSoundAsset?>, IList<ISoundAsset?>);

		/// <remarks>
		/// Assets: 'LegacyBaseSoundAsset[]' in Excalibur, Roboto, 'SoundAsset[]' in Genesis.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		AssetsUnion Assets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundPatchConfigGuid: 'Guid' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Excalibur.<br/>
		/// </remarks>
		Guid SoundPatchConfigGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideIndex: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int OverrideIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOverrideIndex: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool UseOverrideIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
