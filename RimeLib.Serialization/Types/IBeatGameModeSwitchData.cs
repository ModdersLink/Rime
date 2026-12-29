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
	/// BeatGameModeSwitchData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// Default of BeatControlFlowData.UpdateInterval: 1.0 in Glacier.<br/>
	/// </remarks>
	public interface IBeatGameModeSwitchData :
		IBeatControlFlowData
	{
		/// <remarks>
		/// OutputPins: 'CString[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<string> OutputPins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
