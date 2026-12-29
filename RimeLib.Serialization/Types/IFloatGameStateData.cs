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
	/// FloatGameStateData, declared in Excalibur, Genesis, Jupiter, NFS12, PVZGW1, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, NFS12, PVZGW1, Roboto.<br/>
	/// </remarks>
	public interface IFloatGameStateData :
		IGameStateData
	{
		/// <remarks>
		/// GameStateAsset: 'AntRef' in Excalibur, Genesis, Jupiter, NFS12, PVZGW1, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, PVZGW1, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Excalibur, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Genesis, Jupiter, PVZGW1, Roboto, { AssetId: -1 } in NFS12.<br/>
		/// </remarks>
		IAntRef GameStateAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewValue: 'Float32' in NFS12, PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, PVZGW1.<br/>
		/// Default: 0.0 in NFS12, PVZGW1.<br/>
		/// </remarks>
		float NewValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
