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
	/// AoFieldsComponentData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IAoFieldsComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// BakeChunk: 'AoFieldsBakeChunk' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAoFieldsBakeChunk? BakeChunk
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AoOccluder: 'AoFieldsOccluder' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0xc94146f0: 0.25, Strength: 0.5, _field_0xf423f44f: 1, _field_0x8f13a11d: 1.0, _field_0x86f57dd3: 1, _field_0x3617d73c: 1 } in Dingo, { ExtrusionFactor: 0.25, VoxelCountX: 1, SampleBias: 1.0, VoxelCountY: 1, Strength: 0.5, VoxelCountZ: 1 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAoFieldsOccluder AoOccluder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
