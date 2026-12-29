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
	/// BT_SetMoverTune, declared in DAI, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBT_SetMoverTune :
		IBTTaskFunc
	{
		/// <remarks>
		/// MoverTuneId: 'MoverTuneId' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Id: -1 } in DAI.<br/>
		/// </remarks>
		IMoverTuneId MoverTuneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoverTune: 'PVZMoverTuneOverride' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IPVZMoverTuneOverride? MoverTune
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
