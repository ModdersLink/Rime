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
	/// CameraCloudControllerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface ICameraCloudControllerData :
		ICinebotControllerData
	{
		/// <remarks>
		/// CameraCloudEntries: 'CameraCloudEntry[]' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IList<ICameraCloudEntry?> CameraCloudEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackBehavior: 'CameraCloudFallbackBehavior' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		CameraCloudFallbackBehavior FallbackBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreThreshold: 'Int32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		int ScoreThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckOcclusion: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: false in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool CheckOcclusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckTerrain: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: false in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool CheckTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CutOnOcclusion: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: false in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool CutOnOcclusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CutWhenOnTerrain: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: false in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool CutWhenOnTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
