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
	/// AnimatedPointCloudAsset, declared in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IAnimatedPointCloudAsset :
		IAsset
	{
		/// <remarks>
		/// MeshAsset: 'MeshAsset' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IMeshAsset? MeshAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Resource: 'ResourceRef' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		ResourceRef Resource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SampleTrim: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int SampleTrim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecisionSetting: 'PointCloudPrecision' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		PointCloudPrecision PrecisionSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
