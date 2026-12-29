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
	/// CoolStatsEntityData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface ICoolStatsEntityData :
		IEntityData
	{
		/// <remarks>
		/// GameMode: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1 in PVZGW3.<br/>
		/// </remarks>
		int GameMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PointSystemParams: 'PointSystemParamsAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IPointSystemParamsAsset? PointSystemParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
