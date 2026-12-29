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
	/// PVZSaveAsset, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZSaveAsset :
		IAsset
	{
		/// <remarks>
		/// PVZSaveBools: 'PVZSaveBoolAsset[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IPVZSaveBoolAsset?> PVZSaveBools
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PVZSaveStrings: 'PVZSaveStringAsset[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IPVZSaveStringAsset?> PVZSaveStrings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PVZSaveFloats: 'PVZSaveFloatAsset[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IPVZSaveFloatAsset?> PVZSaveFloats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PVZSaveUints: 'PVZSaveUIntAsset[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IPVZSaveUIntAsset?> PVZSaveUints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
