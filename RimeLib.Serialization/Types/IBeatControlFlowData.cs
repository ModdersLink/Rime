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
	/// BeatControlFlowData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// Default of BeatData.PersistOutputs: false in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IBeatControlFlowData :
		IBeatData
	{
		/// <remarks>
		/// UpdateInterval: 'Float32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0.0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		float UpdateInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateFrequency: 'UpdateFrequency' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 1 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		UpdateFrequency UpdateFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
