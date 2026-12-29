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
	/// GlobalIntegerEngramData, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IGlobalIntegerEngramData :
		IGlobalValueEngram
	{
		/// <remarks>
		/// Payload: 'SingleInteger' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { Value: 0 } in Beyond.<br/>
		/// </remarks>
		ISingleInteger Payload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// payload: 'SingleInteger' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Value: 0 } in Glacier.<br/>
		/// </remarks>
		ISingleInteger payload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
