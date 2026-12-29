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
	/// GarbageCollectDescriptor, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGarbageCollectDescriptor
	{
		/// <summary>
		/// The type of GarbageCollectDescriptor.GarbageCollectFunc, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0x0ade6bea: '_type_0x0ade6bea' from Glacier.<br/>
		/// _type_0xf358bafb: '_type_0xf358bafb' from Kingston.<br/>
		/// </remarks>
		public union GarbageCollectFuncUnion(_type_0x0ade6bea, _type_0xf358bafb);

		/// <remarks>
		/// GarbageCollectFunc: '_type_0x0ade6bea' in Glacier, '_type_0xf358bafb' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		GarbageCollectFuncUnion GarbageCollectFunc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GarbageCollectThreshold: 'DiceExpressionGarbageCollectLevel' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		DiceExpressionGarbageCollectLevel GarbageCollectThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemoryOffset: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		uint MemoryOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
