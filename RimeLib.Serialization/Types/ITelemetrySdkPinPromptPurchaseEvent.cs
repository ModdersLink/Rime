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
	/// TelemetrySdkPinPromptPurchaseEvent, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinPromptPurchaseEvent :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// offer_alias: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// </remarks>
		string offer_alias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
