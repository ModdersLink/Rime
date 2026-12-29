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
	/// CopVisionZonesAsset, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface ICopVisionZonesAsset :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// CopVisionZones: 'CopVisionZone[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<ICopVisionZone> CopVisionZones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopPursuitVisionZones: 'CopVisionZone[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ICopVisionZone> CopPursuitVisionZones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
