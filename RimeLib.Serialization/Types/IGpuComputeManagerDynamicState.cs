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
	/// GpuComputeManagerDynamicState, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, Blittable | ValueType in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IGpuComputeManagerDynamicState
	{
		/// <summary>
		/// The type of GpuComputeManagerDynamicState.FeatureOverrides, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x1af51748&gt;: '_type_0x1af51748[]' from Dingo.<br/>
		/// IList&lt;I_type_0x4412ffbd&gt;: '_type_0x4412ffbd[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union FeatureOverridesUnion(IList<I_type_0x1af51748>, IList<I_type_0x4412ffbd>);

		/// <remarks>
		/// FeatureOverrides: '_type_0x1af51748[]' in Dingo, '_type_0x4412ffbd[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		FeatureOverridesUnion FeatureOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
