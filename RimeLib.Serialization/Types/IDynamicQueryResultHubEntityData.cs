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
	/// DynamicQueryResultHubEntityData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IDynamicQueryResultHubEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 2 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputSelect: 'Int32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int InputSelect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HashedInput: 'UInt32[]' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<uint> HashedInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueryResultDebugID: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string QueryResultDebugID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
