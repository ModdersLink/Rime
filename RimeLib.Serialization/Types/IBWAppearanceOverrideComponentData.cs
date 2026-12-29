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
	/// BWAppearanceOverrideComponentData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWAppearanceOverrideComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// HeadOverrideId: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int HeadOverrideId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MorphTargetBundleRef: 'MorphTargetBundleReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Heads: null } in DAI.<br/>
		/// </remarks>
		IMorphTargetBundleReference MorphTargetBundleRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TexturesBundleRef: 'MorphTexturesBundleReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { TextureBundleData: null } in DAI.<br/>
		/// </remarks>
		IMorphTexturesBundleReference TexturesBundleRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
