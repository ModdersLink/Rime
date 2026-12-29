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
	/// CheckedLocalizedStringEntityData, declared in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface ICheckedLocalizedStringEntityData :
		ILocalizedStringEntityBaseData
	{
		/// <remarks>
		/// DynamicStringId: 'LocalizedStringId' in Casablanca, Glacier, Incom, Kingston, Pamplona, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus, Blittable in Pamplona.<br/>
		/// Default: { StringHash: 0 } in Pamplona.<br/>
		/// </remarks>
		ILocalizedStringId? DynamicStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugString: 'CString' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		string DebugString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sid: 'CString' in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
		/// Default: "" in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		string Sid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SidHash: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint SidHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseUtf8Encoding: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool UseUtf8Encoding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
