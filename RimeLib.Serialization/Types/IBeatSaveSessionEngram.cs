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
	/// BeatSaveSessionEngram, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IBeatSaveSessionEngram :
		ISnapshotSessionEngram
	{
		/// <remarks>
		/// ContentMd5: 'Guid' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		Guid ContentMd5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
