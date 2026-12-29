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
	/// TextureSwitchEntityData, declared in Contact, Incom, Roboto, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Incom, Roboto, Walrus.<br/>
	/// </remarks>
	public interface ITextureSwitchEntityData :
		IEntityData
	{
		/// <remarks>
		/// Textures: 'TextureAsset[]' in Contact, Incom, Roboto, Walrus.<br/>
		/// Flags: none in Contact, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		IList<ITextureAsset?> Textures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
