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
	/// SurfaceDamageAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ISurfaceDamageAsset :
		IAsset
	{
		/// <remarks>
		/// NormalmapAtlas: 'TextureBaseAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITextureBaseAsset? NormalmapAtlas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DiffuseAtlas: 'TextureBaseAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITextureBaseAsset? DiffuseAtlas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
