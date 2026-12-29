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
	/// EditBannerProviderEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IEditBannerProviderEntityData :
		IEntityData
	{
		/// <remarks>
		/// StickerCustomizationSettings: 'BannerLiveryCustomizationSettings' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IBannerLiveryCustomizationSettings? StickerCustomizationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SaveSlotItem: 'ItemWrt' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IItemWrt? SaveSlotItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapshotCreationInfo: 'SnapshotCreationInfo' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { HeightResize: 0, WidthResize: 0, HAnchor: 0.75, VAnchor: 0.5, HeightRatio: 0.6 } in Excalibur.<br/>
		/// </remarks>
		ISnapshotCreationInfo SnapshotCreationInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedFilter: 'BannerItemFilterOption' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		BannerItemFilterOption SelectedFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedSlot: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int SelectedSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
