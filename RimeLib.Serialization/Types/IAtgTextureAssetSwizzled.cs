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
	/// AtgTextureAssetSwizzled, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IAtgTextureAssetSwizzled :
		IAtgTextureAsset
	{
		/// <remarks>
		/// Swizzle: 'CraniumTextureSwizzleMask' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { SwizzleA: 3, SwizzleR: 0, SwizzleG: 1, SwizzleB: 2 } in FC26.<br/>
		/// </remarks>
		ICraniumTextureSwizzleMask Swizzle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
