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
	/// LevelInfo, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in PVZGW1, ValueType in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ILevelInfo
	{
		/// <remarks>
		/// XPRequired: 'Int32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0 in PVZGW1.<br/>
		/// </remarks>
		int XPRequired
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitPoints: 'Int32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0 in PVZGW1.<br/>
		/// </remarks>
		int HitPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSlot: 'Int32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0 in PVZGW1.<br/>
		/// </remarks>
		int WeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Level: 'Asset' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAsset? Level
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameMode: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string GameMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDay: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool IsDay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGW1: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool IsGW1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
