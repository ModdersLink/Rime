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
	/// UIRenderCompData, declared in DAI, MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, MOHW, Venice.<br/>
	/// </remarks>
	public interface IUIRenderCompData :
		IUIComponentData
	{
		/// <summary>
		/// The type of UIRenderCompData.BgTexture1, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from DAI, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union BgTexture1Union(ITextureAsset?, IDataContainer?);

		/// <summary>
		/// The type of UIRenderCompData.BgTexture2, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureAsset?: 'TextureAsset' from DAI, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union BgTexture2Union(ITextureAsset?, IDataContainer?);

		/// <remarks>
		/// BackgroundRect0: 'Vec4' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } in DAI, Venice.<br/>
		/// </remarks>
		IVec4 BackgroundRect0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundRect1: 'Vec4' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 0.0, w: 1.0 } in DAI, Venice.<br/>
		/// </remarks>
		IVec4 BackgroundRect1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BgTexture1: 'TextureAsset' in DAI, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, MOHW, Venice.<br/>
		/// </remarks>
		BgTexture1Union BgTexture1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BgTexture2: 'TextureAsset' in DAI, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, MOHW, Venice.<br/>
		/// </remarks>
		BgTexture2Union BgTexture2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlphaMin: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 0.0 in DAI, Venice.<br/>
		/// </remarks>
		float AlphaMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlphaMax: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 0.7 in DAI, Venice.<br/>
		/// </remarks>
		float AlphaMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlphaAnimationSpeed: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 1.0 in DAI, Venice.<br/>
		/// </remarks>
		float AlphaAnimationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlphaOffset: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 0.1 in DAI, Venice.<br/>
		/// </remarks>
		float AlphaOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
