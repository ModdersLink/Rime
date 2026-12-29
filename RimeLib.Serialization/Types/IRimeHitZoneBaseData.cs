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
	/// RimeHitZoneBaseData, declared in Dingo, Dingo_1.0.32.5, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Morrison.<br/>
	/// </remarks>
	public interface IRimeHitZoneBaseData :
		IRimeElementBaseData
	{
		/// <remarks>
		/// HitZoneConfig: 'PadCursorHitZoneConfigAsset' in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Morrison.<br/>
		/// </remarks>
		IPadCursorHitZoneConfigAsset? HitZoneConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitZoneShape: 'GravityWellShape' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// </remarks>
		GravityWellShape HitZoneShape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
