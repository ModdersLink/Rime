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
	/// BFUIStateDriverStateEvent, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Kingston.<br/>
	/// </remarks>
	public interface IBFUIStateDriverStateEvent
	{
		/// <remarks>
		/// State: 'DiceUIStateRef' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { DebugName: "", MachineKey: { Key: 0 }, StateKey: { Key: 0 } } in Kingston.<br/>
		/// </remarks>
		IDiceUIStateRef State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventType: 'BFUIStateDriverStateEventType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		BFUIStateDriverStateEventType EventType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
