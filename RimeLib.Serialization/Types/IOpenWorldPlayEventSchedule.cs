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
	/// OpenWorldPlayEventSchedule, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur.<br/>
	/// </remarks>
	public interface IOpenWorldPlayEventSchedule
	{
		/// <remarks>
		/// StartDateTime: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "15/01/2024-00:00:00" in Excalibur.<br/>
		/// </remarks>
		string StartDateTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cadences: 'OpenWorldPlayEventCadence[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IOpenWorldPlayEventCadence> Cadences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
