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
	/// SavedInputsReadDispatcherData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface ISavedInputsReadDispatcherData :
		IQueuedDispatcherData
	{
		/// <remarks>
		/// InstructionBufferSizeKb: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 1 in FC26.<br/>
		/// </remarks>
		uint InstructionBufferSizeKb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
