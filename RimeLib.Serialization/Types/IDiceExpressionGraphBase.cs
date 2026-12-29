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
	/// DiceExpressionGraphBase, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceExpressionGraphBase :
		IExpressionFunctionTypeInfoAsset
	{
		/// <remarks>
		/// SyncedStateListDescriptor: 'StateListDescriptor' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IStateListDescriptor SyncedStateListDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerSyncedStateListDescriptor: 'StateListDescriptor' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IStateListDescriptor ServerSyncedStateListDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemporaryStateListDescriptor: 'StateListDescriptor' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IStateListDescriptor TemporaryStateListDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistentStateListDescriptor: 'StateListDescriptor' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IStateListDescriptor PersistentStateListDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubSystemUpdateContextRequirements: 'DiceExpressionSubSystem[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<DiceExpressionSubSystem> SubSystemUpdateContextRequirements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FunctionType: 'TypeRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		TypeRef FunctionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodesRequiringSubSystemUpdateContext: 'CString[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<string> NodesRequiringSubSystemUpdateContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubSystemNodeArrayIndicies: 'UInt32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<uint> SubSystemNodeArrayIndicies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubSystemsUsedInGraph: 'DiceExpressionSubSystem[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<DiceExpressionSubSystem> SubSystemsUsedInGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GarbageCollectListDescriptor: 'GarbageCollectListDescriptor' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IGarbageCollectListDescriptor GarbageCollectListDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasStateVariables: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// </remarks>
		bool HasStateVariables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
