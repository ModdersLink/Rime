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
	/// EnlightenDatabaseAsset, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, Venice.<br/>
	/// </remarks>
	public interface IEnlightenDatabaseAsset :
		IAsset
	{
		/// <remarks>
		/// DataVersion: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint DataVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugMeshDataVersion: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint DebugMeshDataVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputSizeX: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint OutputSizeX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputSizeY: 'UInt32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint OutputSizeY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Systems: 'EnlightenDbSystem[]' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		IList<IEnlightenDbSystem> Systems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightProbeSets: 'EnlightenLightProbeSet[]' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		IList<IEnlightenLightProbeSet> LightProbeSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
