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
	/// TelemetrySdkPinNpcHealthNpcTaxonomyEvent, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinNpcHealthNpcTaxonomyEvent :
		ITelemetrySdkPinNpcHealthEvent
	{
		/// <remarks>
		/// partyid_map: 'RawJsonString' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { RawJson: "" } in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		IRawJsonString partyid_map
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		new byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
