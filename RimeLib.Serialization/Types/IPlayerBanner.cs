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
	/// PlayerBanner, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IPlayerBanner :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SmallItemImageTint: 'Vec3' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Morrison.<br/>
		/// </remarks>
		IVec3 SmallItemImageTint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Image: 'TextureAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITextureAsset? Image
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIIcon: 'TextureAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITextureAsset? UIIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmallItemImage: 'TextureAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITextureAsset? SmallItemImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'Guid' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Morrison.<br/>
		/// </remarks>
		Guid Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Title: 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { StringId: 0 } in Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
