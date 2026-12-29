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
	/// DerivedStatFraction, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDerivedStatFraction :
		IDerivedStatBase
	{
		/// <remarks>
		/// dividendCode: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string dividendCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DivisorCode: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string DivisorCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// dividend: 'StatRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// </remarks>
		IStatRef dividend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Divisor: 'StatRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// </remarks>
		IStatRef Divisor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
