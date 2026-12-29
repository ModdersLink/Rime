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
	/// EarlyOutType, declared in Incom, Pamplona, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Incom, Walrus, ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IEarlyOutType
	{
		/// <remarks>
		/// EarlyOutBranchType: 'AntRef' in Incom, Pamplona, Walrus.<br/>
		/// Flags: Blittable in Incom, Pamplona, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Pamplona, Walrus.<br/>
		/// </remarks>
		IAntRef EarlyOutBranchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
