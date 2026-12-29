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
	/// MinimapGamemodeInfoTextureAtlasAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMinimapGamemodeInfoTextureAtlasAsset :
		IAsset
	{
		/// <remarks>
		/// GameModeAreasInfo: 'MinimapGamemodeAreaSdfInfo[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMinimapGamemodeAreaSdfInfo> GameModeAreasInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureAtlas: 'TextureAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITextureAsset? TextureAtlas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
