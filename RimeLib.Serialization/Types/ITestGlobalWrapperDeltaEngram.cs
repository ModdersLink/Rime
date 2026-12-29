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
	/// TestGlobalWrapperDeltaEngram, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface ITestGlobalWrapperDeltaEngram :
		IGlobalValueUpdateEngram
	{
		/// <remarks>
		/// DeltaPayload: 'TestGlobalWrapperPayloadDelta' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// Default: { DeltaB: "", DeltaA: 0 } in Beyond, Glacier.<br/>
		/// </remarks>
		ITestGlobalWrapperPayloadDelta DeltaPayload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
