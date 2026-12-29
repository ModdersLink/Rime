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
	/// ParentReferenceBeatData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// Default of BeatControlFlowData.UpdateInterval: 1.0 in Beyond, Glacier, Morrison.<br/>
	/// Default of BeatControlFlowData.UpdateFrequency: 2 in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IParentReferenceBeatData :
		IBeatControlFlowData
	{
		/// <remarks>
		/// NumOutputsInternal: 'UInt16' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		ushort NumOutputsInternal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
