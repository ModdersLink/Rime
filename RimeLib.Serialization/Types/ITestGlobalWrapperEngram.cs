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
	/// TestGlobalWrapperEngram, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface ITestGlobalWrapperEngram :
		IGlobalValueEngram
	{
		/// <remarks>
		/// Payload: 'TestGlobalWrapperPayload' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { B: "", A: 0 } in Beyond.<br/>
		/// </remarks>
		ITestGlobalWrapperPayload Payload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// payload: 'TestGlobalWrapperPayload' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { B: "", A: 0 } in Glacier.<br/>
		/// </remarks>
		ITestGlobalWrapperPayload payload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
