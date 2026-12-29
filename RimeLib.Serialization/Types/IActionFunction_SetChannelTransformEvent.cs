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
	/// ActionFunction_SetChannelTransformEvent, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IActionFunction_SetChannelTransformEvent :
		IActionFunctionEvent
	{
		/// <remarks>
		/// Value: 'TransformProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITransformProvider? Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Who: 'EntityProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IEntityProvider? Who
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channel: 'MotionMachinePublicTransformChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicTransformChannelData? Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelTransformMode: 'ChannelTransformMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		ChannelTransformMode ChannelTransformMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
