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
	/// CraniumTextureAsset, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25.<br/>
	/// </remarks>
	public interface ICraniumTextureAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// TextureId: 'CString' in FC25.<br/>
		/// Flags: LayoutImmutable in FC25.<br/>
		/// Default: "" in FC25.<br/>
		/// </remarks>
		string TextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Swizzle: 'CraniumTextureSwizzleMask' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { SwizzleA: 3, SwizzleR: 0, SwizzleG: 1, SwizzleB: 2 } in FC25.<br/>
		/// </remarks>
		ICraniumTextureSwizzleMask Swizzle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
