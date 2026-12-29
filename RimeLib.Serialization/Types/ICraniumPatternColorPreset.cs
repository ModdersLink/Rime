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
	/// CraniumPatternColorPreset, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface ICraniumPatternColorPreset :
		ICraniumColorPreset
	{
		/// <remarks>
		/// PatternTexture: 'AtgTextureAssetSwizzled' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgTextureAssetSwizzled? PatternTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTiling: 'CraniumTilingParameters' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { TilingOffset: { x: 0.0, y: 0.0 }, TilingScale: { x: 1.0, y: 1.0 }, TilingEnabled: false } in FC26.<br/>
		/// </remarks>
		ICraniumTilingParameters DefaultTiling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
