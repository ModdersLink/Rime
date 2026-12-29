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
	/// TileAreaEntityData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface ITileAreaEntityData :
		IEntityData
	{
		/// <remarks>
		/// TileConfig: 'TileAreaConfig' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// Default: { TileAnchor: { x: 0.0, y: 0.0, z: 0.0 }, TileResolution: 0, TileSize: 0.0, TileGridWidth: 0, TileGridHeight: 0, TileIndices: null } in Tunguska.<br/>
		/// </remarks>
		ITileAreaConfig TileConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
