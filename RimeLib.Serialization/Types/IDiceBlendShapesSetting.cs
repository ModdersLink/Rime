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
	/// DiceBlendShapesSetting, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceBlendShapesSetting :
		IGpuComputeBaseSetting
	{
		/// <remarks>
		/// BlendShapesResource: 'ResourceRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ResourceRef BlendShapesResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressionSettings: 'DiceBlendShapeCompressionSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceBlendShapeCompressionSettings? CompressionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
