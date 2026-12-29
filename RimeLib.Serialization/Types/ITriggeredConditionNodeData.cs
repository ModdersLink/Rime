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
	/// TriggeredConditionNodeData, declared in DAI, Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana.<br/>
	/// </remarks>
	public interface ITriggeredConditionNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Evaluate: 'AudioGraphNodePort' in DAI, Havana.<br/>
		/// Flags: Blittable in DAI, Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in DAI, Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort Evaluate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Conditions: 'ConditionGroup[]' in DAI, Havana.<br/>
		/// Flags: none in DAI, Havana.<br/>
		/// </remarks>
		IList<IConditionGroup?> Conditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
