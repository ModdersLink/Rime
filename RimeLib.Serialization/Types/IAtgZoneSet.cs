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
	/// AtgZoneSet, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IAtgZoneSet :
		IAsset
	{
		/// <remarks>
		/// Zones: 'AtgZone[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IAtgZone> Zones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoneTextures: 'AtgZoneTexture[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IAtgZoneTexture> ZoneTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoneAllName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string ZoneAllName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoneAllCenterUV: 'Vec2' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { x: 0.5, y: 0.5 } in FC26.<br/>
		/// </remarks>
		IVec2 ZoneAllCenterUV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
