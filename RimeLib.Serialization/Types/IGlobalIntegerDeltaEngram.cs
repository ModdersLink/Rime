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
	/// GlobalIntegerDeltaEngram, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IGlobalIntegerDeltaEngram :
		IGlobalValueUpdateEngram
	{
		/// <remarks>
		/// DeltaPayload: 'SingleInteger' in Beyond, Glacier.<br/>
		/// Flags: Blittable in Beyond, Glacier.<br/>
		/// Default: { Value: 0 } in Beyond, Glacier.<br/>
		/// </remarks>
		ISingleInteger DeltaPayload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
