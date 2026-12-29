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
	/// PVZSaveStringAsset, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZSaveStringAsset :
		IPVZSaveBaseAsset
	{
		/// <remarks>
		/// PVZStringSaves: 'PVZSaveTypeString[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IPVZSaveTypeString> PVZStringSaves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
