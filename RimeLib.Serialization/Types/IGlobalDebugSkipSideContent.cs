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
	/// GlobalDebugSkipSideContent, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IGlobalDebugSkipSideContent
	{
		/// <remarks>
		/// DebugSkipSideContent: 'GlobalDebugSkipSideContentPreset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { SideContentStateContainers: null, DebugSkipName: "", CompleteSideQuestsIds: null, SideContentProperties: null, DebugSkipNamePreset: 0 } in Morrison.<br/>
		/// </remarks>
		IGlobalDebugSkipSideContentPreset DebugSkipSideContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyOnQuestIds: 'UInt32[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<uint> ApplyOnQuestIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
