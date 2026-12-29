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
	/// TextureMixEntityData, declared in Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25.<br/>
	/// </remarks>
	public interface ITextureMixEntityData :
		IGeneratedTextureEntityAbstractData
	{
		/// <remarks>
		/// TextureMixParameters: 'TextureMixInputParameter[]' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IList<ITextureMixInputParameter> TextureMixParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureId: 'Int32' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		int TextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
