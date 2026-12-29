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
	/// LensFlareElementAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ILensFlareElementAsset :
		ILensFlareElementAssetBase
	{
		/// <summary>
		/// The type of LensFlareElementAsset.Element, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x986f20f7?: '_type_0x986f20f7' from Dingo.<br/>
		/// I_type_0xd00fe5bb?: '_type_0xd00fe5bb' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ElementUnion(I_type_0x986f20f7?, I_type_0xd00fe5bb?);

		/// <remarks>
		/// Element: '_type_0x986f20f7' in Dingo, '_type_0xd00fe5bb' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ElementUnion Element
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
