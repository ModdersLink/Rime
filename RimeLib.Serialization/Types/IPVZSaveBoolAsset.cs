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
	/// PVZSaveBoolAsset, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZSaveBoolAsset :
		IPVZSaveBaseAsset
	{
		/// <remarks>
		/// PVZBoolSaves: 'PVZSaveTypeBool[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IPVZSaveTypeBool> PVZBoolSaves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
