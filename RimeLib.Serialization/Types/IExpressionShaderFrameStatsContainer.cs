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
	/// ExpressionShaderFrameStatsContainer, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IExpressionShaderFrameStatsContainer :
		IExpressionShaderFrameStatsBase
	{
		/// <remarks>
		/// BaseStats: 'ExpressionShaderFrameStats' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { _field_0x889580c9: 0, InstanceCount: 0, _field_0x3b23fae1: 0, _field_0x25c98d6b: 0, _field_0xa3c0c64e: 0, _field_0xda073660: 0, _field_0x4194e28c: 0, _field_0xafc7e276: 0, _field_0x2b0b4979: 0 } in Dingo, { IndirectDrawCallCount: 0, IndirectInstanceCount: 0, DrawCallCount: 0, _field_0x22ac0fae: 0, PermutationGroupCount: 0, InstanceCount: 0, PrimitiveCount: 0, TotalDrawCallCount: 0, PermutationCount: 0 } in Dingo_1.0.32.5, { PrimitiveCount: 0, PermutationCount: 0, InstanceCount: 0, DrawCallCount: 0, PermutationGroupCount: 0 } in FC25, Madden25, { PrimitiveCount: 0, PermutationCount: 0, IndirectDrawCallCount: 0, InstanceCount: 0, DrawCallCount: 0, PermutationGroupCount: 0 } in FC26, { PermutationCount: 0, InstanceCount: 0, IndirectDrawCallCount: 0, PrimitiveCount: 0, TotalDrawCallCount: 0, PermutationGroupCount: 0, IndirectInstanceCount: 0, DrawCallCount: 0 } in Glacier.<br/>
		/// </remarks>
		IExpressionShaderFrameStats BaseStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
