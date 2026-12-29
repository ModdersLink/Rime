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
	/// ORControlFlowData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IORControlFlowData :
		IBeatLogicalOperationControlFlowData
	{
		/// <remarks>
		/// DebugSkipPreset: 'DebugSkipPresetSetting[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IDebugSkipPresetSetting> DebugSkipPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
