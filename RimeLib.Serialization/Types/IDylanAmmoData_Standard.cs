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
	/// DylanAmmoData_Standard, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDylanAmmoData_Standard :
		IDylanAmmoDataBase
	{
		/// <remarks>
		/// ReloadPresentation: 'BWTimelineReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Timeline: null } in Morrison.<br/>
		/// </remarks>
		IBWTimelineReference ReloadPresentation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadTag: 'BWTimelineTagRef' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { TagHash: 0 } in Morrison.<br/>
		/// </remarks>
		IBWTimelineTagRef ReloadTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoReloadWhenEmpty: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool AutoReloadWhenEmpty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
