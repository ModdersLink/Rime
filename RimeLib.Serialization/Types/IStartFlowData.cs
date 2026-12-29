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
	/// StartFlowData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// Default of BeatData.AutoStart: true in Beyond, Glacier, Morrison.<br/>
	/// Default of BeatElement.Scope: 0 in Beyond.<br/>
	/// </remarks>
	public interface IStartFlowData :
		IBeatControlFlowData
	{
		/// <remarks>
		/// InputPinIndex: 'Int32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: -1 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		int InputPinIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
