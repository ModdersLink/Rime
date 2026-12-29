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
	/// BFUIDeeplinkFlowStateRef, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIDeeplinkFlowStateRef :
		IDataContainer
	{
		/// <remarks>
		/// TargetNode: 'DiceUIFlowNavigationStateRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { DebugName: "", GraphKey: { Key: 0 }, NodeKey: { Key: 0 } } in Glacier.<br/>
		/// </remarks>
		IDiceUIFlowNavigationStateRef TargetNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
