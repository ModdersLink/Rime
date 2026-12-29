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
	/// BFUIDeeplinkFlowEventRef, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIDeeplinkFlowEventRef :
		IDataContainer
	{
		/// <remarks>
		/// TargetEvent: 'DiceUIFlowEventRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { GraphEventId: "", GraphKey: { Key: 0 }, EventType: 3 } in Glacier.<br/>
		/// </remarks>
		IDiceUIFlowEventRef TargetEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
