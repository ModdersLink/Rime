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
	/// DingoMAPAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoMAPAsset :
		IAsset
	{
		/// <remarks>
		/// Lods: 'DingoMapDataLod[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IDingoMapDataLod> Lods
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaveMap: 'TextureAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ITextureAsset? WaveMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowRes: 'RimeTextureAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IRimeTextureAsset? LowRes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResolutionScaleFactor: 'PlatformScalableFloat' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Ios: 1.0, Linux: 1.0, Default: 1.0, Xbsx: 1.0, Android: 1.0, Nx: 1.0, Osx: 1.0, Ps4: 1.0, Xb1: 1.0, Ps5: 1.0, Sprout: 1.0 } in Dingo, { Ios: 1.0, Linux: 1.0, Osx: 1.0, Ps5: 1.0, Nx: 1.0, Default: 1.0, Android: 1.0, Xb1: 1.0, Sprout: 1.0, Ps4: 1.0, Xbsx: 1.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlatformScalableFloat ResolutionScaleFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x27d5c7cd: 'Vec2' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec2 _field_0x27d5c7cd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5f6e96eb: 'Vec2' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec2 _field_0x5f6e96eb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
