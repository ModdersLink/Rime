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
	/// DebugPropertiesContainer, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDebugPropertiesContainer :
		IDataContainer
	{
		/// <remarks>
		/// DataDefinitionAsset: 'BlockoutProceduralDataDefinitionAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IBlockoutProceduralDataDefinitionAsset? DataDefinitionAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Color: 'Vec4' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Dingo, { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec4 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Properties: 'DebugProperty[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IDebugProperty?> Properties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
