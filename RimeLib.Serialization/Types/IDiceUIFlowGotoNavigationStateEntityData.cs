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
	/// DiceUIFlowGotoNavigationStateEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIFlowGotoNavigationStateEntityData :
		IEntityData
	{
		/// <remarks>
		/// Source: 'DiceUIFlowStateRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { DebugName: "", GraphKey: { Key: 0 }, NodeKey: { Key: 0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceUIFlowStateRef Source
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'DiceUIFlowNavigationStateRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { DebugName: "", GraphKey: { Key: 0 }, NodeKey: { Key: 0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceUIFlowNavigationStateRef Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Graph: 'DiceUIFlowGraphAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceUIFlowGraphAsset? Graph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionProperties: 'DicePropertyInterfaceMember[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IDicePropertyInterfaceMember> TransitionProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionDirection: 'ViewTransitionDirection' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1692871542 in Glacier.<br/>
		/// </remarks>
		ViewTransitionDirection TransitionDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HistoryPolicy: 'DiceUIFlowHistoryPolicy' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		DiceUIFlowHistoryPolicy HistoryPolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionType: 'DiceUIFlowTransitionType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		DiceUIFlowTransitionType TransitionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
