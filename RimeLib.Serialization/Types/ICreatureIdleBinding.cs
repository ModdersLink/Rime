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
	/// CreatureIdleBinding, declared in Incom, Pamplona, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Incom, Walrus, ValueType in Pamplona.<br/>
	/// </remarks>
	public interface ICreatureIdleBinding
	{
		/// <remarks>
		/// IdleTurnAngle: 'AntRef' in Incom, Pamplona, Walrus.<br/>
		/// Flags: Blittable in Incom, Pamplona, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Pamplona, Walrus.<br/>
		/// </remarks>
		IAntRef IdleTurnAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdleTurnTrigger: 'AntRef' in Incom, Pamplona, Walrus.<br/>
		/// Flags: Blittable in Incom, Pamplona, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Pamplona, Walrus.<br/>
		/// </remarks>
		IAntRef IdleTurnTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntInIdle: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef AntInIdle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntInIdleTurn: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef AntInIdleTurn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
