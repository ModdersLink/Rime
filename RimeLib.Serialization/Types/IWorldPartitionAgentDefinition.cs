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
	/// WorldPartitionAgentDefinition, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IWorldPartitionAgentDefinition
	{
		/// <summary>
		/// The type of WorldPartitionAgentDefinition.Layers, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x4383fce9&gt;: '_type_0x4383fce9[]' from Dingo.<br/>
		/// IList&lt;I_type_0x1f7cc312&gt;: '_type_0x1f7cc312[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union LayersUnion(IList<I_type_0x4383fce9>, IList<I_type_0x1f7cc312>);

		/// <remarks>
		/// _field_0x0d6634bb: '_type_0xe780cd3b' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { _field_0xe4e80e39: null, Name: "", Range: 0, DebugDrawPriority: 100, Radius: 0.0, LoadAttribute: 0, ResolveSetting: 0 } in Dingo.<br/>
		/// </remarks>
		I_type_0xe780cd3b _field_0x0d6634bb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Layers: '_type_0x4383fce9[]' in Dingo, '_type_0x1f7cc312[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		LayersUnion Layers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb42bd069: '_type_0x88292c56' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { Name: "", _field_0x002d8756: null, DebugDrawPriority: 100, Range: 0, LoadAttribute: 0, Radius: 0.0, ResolveSetting: 0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		I_type_0x88292c56 _field_0xb42bd069
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
