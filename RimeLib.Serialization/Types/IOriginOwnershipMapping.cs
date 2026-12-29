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
	/// OriginOwnershipMapping, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Whiteshark.<br/>
	/// </remarks>
	public interface IOriginOwnershipMapping
	{
		/// <remarks>
		/// OfferId: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string OfferId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Licenses: 'CString[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<string> Licenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
