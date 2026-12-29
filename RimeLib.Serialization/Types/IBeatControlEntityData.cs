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
	/// BeatControlEntityData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IBeatControlEntityData :
		IBeatEntityData
	{
		/// <remarks>
		/// DespawnTimeOut: 'UInt32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 1 in Beyond, Morrison.<br/>
		/// </remarks>
		uint DespawnTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreventImmediateDespawn: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool PreventImmediateDespawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DespawnTimeout: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		uint DespawnTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
