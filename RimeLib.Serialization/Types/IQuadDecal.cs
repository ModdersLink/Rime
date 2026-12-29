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
	/// QuadDecal, declared in Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IQuadDecal :
		IFillDecalBase
	{
		/// <remarks>
		/// Positions: 'Vec3[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IVec3> Positions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AtlasTileTemplate: 'TerrainQuadDecalAtlasTileTemplateData' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ITerrainQuadDecalAtlasTileTemplateData? AtlasTileTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AtlasTile: 'TerrainQuadDecalAtlasTile' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0xc9fd5dee: 1, _field_0x35917b83: 0, _field_0x65bb75d5: 1, _field_0x474826e2: 0, _field_0x6ab0fb3f: false, _field_0x37b83893: false } in Dingo, { TileCountX: 1, TileCountY: 1, TileIndexX: 0, TileIndexY: 0, FlipX: false, FlipY: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ITerrainQuadDecalAtlasTile AtlasTile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserMasks: 'Vec4' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Glacier.<br/>
		/// </remarks>
		new IVec4 UserMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
