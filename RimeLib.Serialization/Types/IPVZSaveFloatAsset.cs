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
	/// PVZSaveFloatAsset, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZSaveFloatAsset :
		IPVZSaveBaseAsset
	{
		/// <remarks>
		/// PVZFloatSaves: 'PVZSaveTypeFloat[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IPVZSaveTypeFloat> PVZFloatSaves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
