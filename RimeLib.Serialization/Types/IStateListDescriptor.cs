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
	/// StateListDescriptor, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IStateListDescriptor
	{
		/// <remarks>
		/// StateDescriptors: 'StateDescriptor[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IStateDescriptor> StateDescriptors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateListSize: 'UInt32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		uint StateListSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultBools: 'UInt8[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<byte> DefaultBools
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolCount: 'UInt32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		uint BoolCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Replication: 'NetworkDescriptor' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// Default: { NetworkedBools: null, BoolsMemoryOffset: 0, BoolCount: 0, IntDescriptors: null, FloatDescriptors: null, QuatDescriptors: null } in Casablanca, { FloatDescriptors: null, DiceBitFieldDescriptors: null, QuatDescriptors: null, DiceEntityIdDescriptors: null, IntDescriptors: null } in Glacier, { QuatDescriptors: null, FloatDescriptors: null, DiceBitFieldDescriptors: null, DiceEntityIdDescriptors: null, IntDescriptors: null } in Kingston.<br/>
		/// </remarks>
		INetworkDescriptor Replication
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Correction: 'NetworkDescriptor' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// Default: { NetworkedBools: null, BoolsMemoryOffset: 0, BoolCount: 0, IntDescriptors: null, FloatDescriptors: null, QuatDescriptors: null } in Casablanca, { FloatDescriptors: null, DiceBitFieldDescriptors: null, QuatDescriptors: null, DiceEntityIdDescriptors: null, IntDescriptors: null } in Glacier, { QuatDescriptors: null, FloatDescriptors: null, DiceBitFieldDescriptors: null, DiceEntityIdDescriptors: null, IntDescriptors: null } in Kingston.<br/>
		/// </remarks>
		INetworkDescriptor Correction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubStateListDescriptors: 'StateListDescriptor[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IStateListDescriptor> SubStateListDescriptors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceId: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string InstanceId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableBlocks: 'DiceExpressionVariableBlock[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IDiceExpressionVariableBlock> VariableBlocks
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
