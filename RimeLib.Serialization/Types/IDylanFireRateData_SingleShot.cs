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
	/// DylanFireRateData_SingleShot, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDylanFireRateData_SingleShot :
		IDylanFireRateDataBase
	{
		/// <remarks>
		/// RefireBufferTime: 'StatFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.25 } in Morrison.<br/>
		/// </remarks>
		IStatFloat RefireBufferTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireDelay: 'StatFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Morrison.<br/>
		/// </remarks>
		IStatFloat FireDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
