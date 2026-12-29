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
	/// SurfaceDecalPreset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ISurfaceDecalPreset :
		ISurfaceDecalAssetBase
	{
		/// <summary>
		/// The type of SurfaceDecalPreset.DecalAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x80279a47: '_type_0x80279a47' from Dingo.<br/>
		/// I_type_0x3a09772a: '_type_0x3a09772a' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union DecalAssetUnion(I_type_0x80279a47, I_type_0x3a09772a);

		/// <remarks>
		/// DecalAsset: '_type_0x80279a47' in Dingo, '_type_0x3a09772a' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Asset: null, ParameterValues: null } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		DecalAssetUnion DecalAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
