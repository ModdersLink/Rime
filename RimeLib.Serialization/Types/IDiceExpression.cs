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
	/// DiceExpression, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IDiceExpression :
		IDataContainer,
		IDiceExpressionBase
	{
		/// <remarks>
		/// FunctionType: 'TypeRef' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// </remarks>
		new TypeRef FunctionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SyncedStateListDescriptor: 'StateListDescriptor' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { StateDescriptors: null, StateListSize: 0, DefaultBools: null, BoolCount: 0, Replication: { NetworkedBools: null, BoolsMemoryOffset: 0, BoolCount: 0, IntDescriptors: null, FloatDescriptors: null, QuatDescriptors: null }, Correction: { NetworkedBools: null, BoolsMemoryOffset: 0, BoolCount: 0, IntDescriptors: null, FloatDescriptors: null, QuatDescriptors: null } } in Casablanca.<br/>
		/// </remarks>
		new IStateListDescriptor SyncedStateListDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistentStateListDescriptor: 'StateListDescriptor' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { StateDescriptors: null, StateListSize: 0, DefaultBools: null, BoolCount: 0, Replication: { NetworkedBools: null, BoolsMemoryOffset: 0, BoolCount: 0, IntDescriptors: null, FloatDescriptors: null, QuatDescriptors: null }, Correction: { NetworkedBools: null, BoolsMemoryOffset: 0, BoolCount: 0, IntDescriptors: null, FloatDescriptors: null, QuatDescriptors: null } } in Casablanca.<br/>
		/// </remarks>
		new IStateListDescriptor PersistentStateListDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemporaryStateListDescriptor: 'StateListDescriptor' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { StateDescriptors: null, StateListSize: 0, DefaultBools: null, BoolCount: 0, Replication: { NetworkedBools: null, BoolsMemoryOffset: 0, BoolCount: 0, IntDescriptors: null, FloatDescriptors: null, QuatDescriptors: null }, Correction: { NetworkedBools: null, BoolsMemoryOffset: 0, BoolCount: 0, IntDescriptors: null, FloatDescriptors: null, QuatDescriptors: null } } in Casablanca.<br/>
		/// </remarks>
		new IStateListDescriptor TemporaryStateListDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionFunction: 'DiceExpressionGraph' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IDiceExpressionGraph? ExpressionFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
