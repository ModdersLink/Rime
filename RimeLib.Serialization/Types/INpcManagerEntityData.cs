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
	/// NpcManagerEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface INpcManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// BrainAliveHashes: 'UInt32[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<uint> BrainAliveHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrainHashes: 'UInt32[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<uint> BrainHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Brains: 'BehaviorTreeData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IBehaviorTreeData?> Brains
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Condition: 'BoolProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugSpawningData: 'DebugSpawningNpcDatas' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IDebugSpawningNpcDatas? DebugSpawningData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
