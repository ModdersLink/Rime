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
	/// DiceExpressionVariableBlock, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceExpressionVariableBlock
	{
		/// <summary>
		/// The type of DiceExpressionVariableBlock.BlockInterpolateFunc, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0xe96ffcf1: '_type_0xe96ffcf1' from Glacier.<br/>
		/// _type_0x0835c923: '_type_0x0835c923' from Kingston.<br/>
		/// </remarks>
		public union BlockInterpolateFuncUnion(_type_0xe96ffcf1, _type_0x0835c923);

		/// <remarks>
		/// BlockInterpolateFunc: '_type_0xe96ffcf1' in Glacier, '_type_0x0835c923' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		BlockInterpolateFuncUnion BlockInterpolateFunc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Info: 'DiceExpressionVariableBlockInfo' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Count: 0, ElementSize: 0, ActiveStartAddress: 0, MemoryStartAddress: 0 } in Glacier, { ElementSize: 0, ActiveStartAddress: 0, MemoryStartAddress: 0, Count: 0 } in Kingston.<br/>
		/// </remarks>
		IDiceExpressionVariableBlockInfo Info
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
