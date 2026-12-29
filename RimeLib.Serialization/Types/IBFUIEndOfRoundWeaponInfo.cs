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
	/// BFUIEndOfRoundWeaponInfo, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUIEndOfRoundWeaponInfo
	{
		/// <remarks>
		/// attachmentInfo: 'BFUIEndOfRoundWeaponAttachmentInfo' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { MagazineReference: { Atlas: null, TextureInfoIndex: 0 }, BarrelReference: { Atlas: null, TextureInfoIndex: 0 }, LeftRailReference: { Atlas: null, TextureInfoIndex: 0 }, MuzzleReference: { Atlas: null, TextureInfoIndex: 0 }, BottomRailReference: { Atlas: null, TextureInfoIndex: 0 }, MagWellReference: { Atlas: null, TextureInfoIndex: 0 }, SightReference: { Atlas: null, TextureInfoIndex: 0 }, TopRailReference: { Atlas: null, TextureInfoIndex: 0 }, OpticAccessoryReference: { Atlas: null, TextureInfoIndex: 0 }, IsDefaultOpticAccessory: false, IsDefaultMuzzle: false, IsDefaultLeftRail: false, IsDefaultBarrel: false, IsDefaultMagazine: false, IsDefaultSight: false, IsDefaultBottomRail: false, IsDefaultMagWell: false, IsDefaultTopRail: false } in Glacier.<br/>
		/// </remarks>
		IBFUIEndOfRoundWeaponAttachmentInfo attachmentInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImageReference: 'BFUIHardwareIconReference' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Atlas: null, TextureInfoIndex: 0 } in Glacier.<br/>
		/// </remarks>
		IBFUIHardwareIconReference ImageReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'LocalizedString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILocalizedString? Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetsAsset: '_type_0xf4773d80' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0xf4773d80? OffsetsAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PackageName: 'LocalizedString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILocalizedString? PackageName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassIcon: 'SvgImage' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISvgImage? ClassIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PointsInfo: 'BFUIEndOfRoundWeaponPointsInfo' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxPointCost: 0, CurrentPointCost: 0 } in Glacier.<br/>
		/// </remarks>
		IBFUIEndOfRoundWeaponPointsInfo PointsInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponPackageId: 'PackageId' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Id: 0 } in Glacier.<br/>
		/// </remarks>
		IPackageId WeaponPackageId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MasteryLevel: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int MasteryLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PackageId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint PackageId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
