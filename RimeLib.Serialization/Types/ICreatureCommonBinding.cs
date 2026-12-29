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
	/// CreatureCommonBinding, declared in Incom, Pamplona, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom, Pamplona, Walrus.<br/>
	/// </remarks>
	public interface ICreatureCommonBinding
	{
		/// <remarks>
		/// EarlyOutBranchTypes: 'EarlyOutType[]' in Incom, Pamplona, Walrus.<br/>
		/// Flags: none in Incom, Pamplona, Walrus.<br/>
		/// </remarks>
		IList<IEarlyOutType> EarlyOutBranchTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpAngle: 'AntRef' in Incom, Pamplona, Walrus.<br/>
		/// Flags: Blittable in Incom, Pamplona, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Pamplona, Walrus.<br/>
		/// </remarks>
		IAntRef WarpAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BreakoutEarly: 'AntRef' in Incom, Pamplona, Walrus.<br/>
		/// Flags: Blittable in Incom, Pamplona, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Pamplona, Walrus.<br/>
		/// </remarks>
		IAntRef BreakoutEarly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanLeaveState: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef CanLeaveState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
